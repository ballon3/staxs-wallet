# Squarespace DNS (Custom Domains)

Typical setup:

- `wallet.staxs.dev` -> Vercel
- `api.staxs.dev` -> Railway or AWS Application Load Balancer

Optional:

- `docs.staxs.dev` -> Vercel (VitePress site under `docs/`)

## Records

- `wallet` CNAME -> `cname.vercel-dns.com`
- `api` CNAME -> `<your-railway-service>.railway.app` or `<your-alb-dns-name>`

Optional docs domain:

- `docs` CNAME -> `cname.vercel-dns.com`

After DNS propagates:

- Frontend: `https://wallet.staxs.dev`
- API: `https://api.staxs.dev/health`

## AWS Notes

- You do not need to move the domain into Route53 to use AWS ECS Fargate.
- If Terraform is managing infrastructure but not DNS, leave `route53_zone_id` unset and create the `api` record in Squarespace manually.
- If you request an ACM certificate for `api.staxs.dev`, AWS will give you DNS validation records. Add those CNAME records in Squarespace DNS.
