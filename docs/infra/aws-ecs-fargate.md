# AWS ECS Fargate Migration

This stack moves the API from Railway to AWS using Terraform and supports a two-phase migration path:

1. Run the API on ECS Fargate while keeping the current Railway Postgres database.
2. Provision Amazon RDS Postgres, copy the data, and switch the ECS service to the AWS database.

Terraform lives in `infra/terraform/aws-ecs-fargate`.

## What Terraform Creates

- VPC with public, private app, and private database subnets across two AZs
- Internet gateway and a single NAT gateway
- Application Load Balancer with optional HTTPS
- ECS cluster, task definition, and Fargate service for the ASP.NET API
- ECR repository for the API image
- CloudWatch log group for container logs
- Secrets Manager secret for runtime secrets
- Optional RDS Postgres instance when `database_mode = "rds"`
- Optional Route53 alias record for `api_domain_name` if your DNS is actually hosted in Route53

## Before You Apply

Required tools:

- Terraform `>= 1.6`
- AWS CLI authenticated to the target account
- Docker for building the API image
- `pg_dump` and `psql` for database migration

If you use AWS CLI profiles or AWS SSO locally, use one of these modes before running Terraform:

- Profile mode: set `aws_profile` in `terraform.tfvars` and let Terraform resolve the profile itself.
- Exported credential mode: export `AWS_ACCESS_KEY_ID`, `AWS_SECRET_ACCESS_KEY`, and `AWS_SESSION_TOKEN` into the shell, and leave `aws_profile = null`.

Do not set both a profile and exported credentials at the same time, because the AWS provider will prefer the profile and ignore the exported keys.

Create a working variables file:

```bash
cd infra/terraform/aws-ecs-fargate
cp terraform.tfvars.example terraform.tfvars
```

DNS note:

- Your domain can stay hosted on Squarespace. You do not need to migrate DNS into Route53 to use this stack.
- If DNS remains on Squarespace, leave `route53_zone_id = null` and create the `api` DNS record in Squarespace manually.
- Keep `api_domain_name` set if you want the docs and outputs to reflect the real public hostname.

## Phase 1: Move Compute from Railway to ECS

Use the current Railway Postgres URL first so the app cutover is low-risk.

Set these values in `terraform.tfvars`:

- `database_mode = "external"`
- `external_database_url = "postgresql://..."` using Railway `DATABASE_PUBLIC_URL` or another publicly reachable Postgres URL
- `cors_origins = "https://wallet.staxs.dev,https://staxs.dev"`
- `aws_profile = "<your-aws-cli-profile>"` only if Terraform should resolve the profile directly
- `jwt_secret_key = "<your current Railway JWT_SECRET_KEY>"` so existing tokens remain valid during migration
- `google_client_id = "<your-google-web-client-id.apps.googleusercontent.com>"` to match the current Railway environment
- `certificate_arn` for HTTPS on the AWS load balancer
- `api_domain_name = "api.staxs.dev"`
- `route53_zone_id = null` if DNS stays on Squarespace

Apply the stack:

```bash
terraform init
terraform plan
terraform apply
```

Build and push the API image to ECR after Terraform outputs the repository URL:

```bash
AWS_ACCOUNT_ID=$(aws sts get-caller-identity --query Account --output text)
AWS_REGION=us-east-1
ECR_REPO=$(terraform output -raw ecr_repository_url)

aws ecr get-login-password --region "$AWS_REGION" | docker login --username AWS --password-stdin "$AWS_ACCOUNT_ID.dkr.ecr.$AWS_REGION.amazonaws.com"
docker build -f Dockerfile.railway -t "$ECR_REPO:latest" .
docker push "$ECR_REPO:latest"

terraform apply -var image_tag=latest
```

If DNS is hosted on Squarespace, point your API hostname to the ALB after Terraform applies:

- For a subdomain such as `api.staxs.dev`, create a `CNAME` in Squarespace DNS pointing `api` to the ALB DNS name from `terraform output -raw alb_dns_name`.
- If Squarespace DNS does not allow the exact record shape you need, keep using the AWS ALB hostname temporarily until DNS is corrected.

## Squarespace Cutover Checklist

After `terraform apply`, use this sequence if Squarespace continues to host DNS:

1. Run `terraform output -raw alb_dns_name` and copy the ALB hostname.
2. In Squarespace DNS, create or update the `api` `CNAME` so it points to that ALB hostname.
3. If you requested an ACM certificate for `api.staxs.dev`, copy the ACM validation `CNAME` record name and value from AWS and add them in Squarespace DNS.
4. Wait for the ACM certificate status to become `Issued` before expecting HTTPS on the ALB listener to work.
5. Verify `https://api.staxs.dev/health` and `https://api.staxs.dev/swagger` after DNS propagation completes.
6. Keep the old Railway DNS target available until the ECS endpoint is confirmed healthy.

Verify:

- `GET /health`
- `GET /swagger`
- Auth flow against the Railway-backed database from the ECS endpoint

At this point the application is off Railway compute, but still reading and writing the same Railway database.

Do not use `postgres.railway.internal` or other Railway private hostnames for ECS on AWS. Those only work inside Railway's private network.

## Phase 2: Move the Database to Amazon RDS

Change `terraform.tfvars`:

- Switch `database_mode` from `external` to `rds`
- Remove `external_database_url`
- Set `db_instance_class`, `db_multi_az`, and snapshot settings for your target environment

Apply Terraform again to create the RDS instance:

```bash
terraform apply
```

Export Railway Postgres:

```bash
export SOURCE_DATABASE_URL='postgresql://railway-user:railway-password@railway-host:5432/railway'
pg_dump --format=custom --no-owner --no-privileges --dbname "$SOURCE_DATABASE_URL" --file staxs-wallet-railway.dump
```

Get the new RDS connection details:

```bash
terraform output -raw database_endpoint
aws secretsmanager get-secret-value \
  --secret-id $(terraform output -raw runtime_secret_arn) \
  --query SecretString \
  --output text
```

Restore into RDS:

```bash
export TARGET_DATABASE_URL='Host=<rds-endpoint>;Port=5432;Database=staxs_wallet;Username=staxs_admin;Password=<password>'

TARGET_DATABASE_URL_URI=$(python3 - <<'PY'
from urllib.parse import quote_plus
import os

parts = dict(item.split('=', 1) for item in os.environ['TARGET_DATABASE_URL'].split(';') if item)
uri = "postgresql://{user}:{password}@{host}:{port}/{db}".format(
    user=quote_plus(parts['Username']),
    password=quote_plus(parts['Password']),
    host=parts['Host'],
    port=parts['Port'],
    db=parts['Database'],
)
print(uri)
PY
)

pg_restore --no-owner --no-privileges --clean --if-exists --dbname "$TARGET_DATABASE_URL_URI" staxs-wallet-railway.dump
```

Run a final cutover during a short write freeze:

1. Disable writes to the Railway-backed app or put the site in maintenance mode.
2. Take one last `pg_dump` from Railway.
3. Restore the final dump into RDS.
4. Run `terraform apply` so ECS picks up the new secret payload and uses the RDS connection string.
5. Confirm login, balances, transfers, and admin actions against the AWS endpoint.

## Operational Notes

- The stack uses a single NAT gateway to keep the layout simple. This is fine for initial migration but it has a fixed monthly cost.
- ECS tasks run in private subnets and are exposed only through the ALB.
- ECS sets both `PORT` and `ASPNETCORE_URLS` so the runtime matches the current Railway shape, even though the app already binds from `PORT`.
- Reusing the current `JWT_SECRET_KEY` during phase 1 avoids forcing all users to log in again during the compute cutover.
- `GOOGLE_CLIENT_ID` is carried into ECS for parity with Railway and future backend token verification, but the current backend implementation does not yet enforce Google token audience validation.
- ACM certificate validation still works even if DNS is on Squarespace, but the validation CNAME records must be created in Squarespace rather than Route53.
- The API still applies EF Core migrations on startup. That is acceptable for a single-service deployment, but consider a dedicated migration step if you later scale deployment concurrency.
- If you rotate the generated JWT secret, all existing sessions become invalid.
