variable "project_name" {
  description = "Short project identifier used in resource names."
  type        = string
  default     = "staxs-wallet"
}

variable "environment" {
  description = "Deployment environment name."
  type        = string
  default     = "prod"
}

variable "aws_region" {
  description = "AWS region for all resources."
  type        = string
  default     = "us-east-1"
}

variable "aws_profile" {
  description = "Optional local AWS CLI profile name used by Terraform for plan/apply."
  type        = string
  default     = null
}

variable "availability_zones" {
  description = "Two availability zones used by the VPC subnets."
  type        = list(string)
  default     = ["us-east-1a", "us-east-1b"]

  validation {
    condition     = length(var.availability_zones) == 2
    error_message = "Provide exactly two availability zones."
  }
}

variable "vpc_cidr" {
  description = "CIDR block for the AWS VPC."
  type        = string
  default     = "10.42.0.0/16"
}

variable "public_subnet_cidrs" {
  description = "CIDR blocks for the public subnets."
  type        = list(string)
  default     = ["10.42.0.0/24", "10.42.1.0/24"]

  validation {
    condition     = length(var.public_subnet_cidrs) == 2
    error_message = "Provide exactly two public subnet CIDRs."
  }
}

variable "private_subnet_cidrs" {
  description = "CIDR blocks for the private application subnets."
  type        = list(string)
  default     = ["10.42.10.0/24", "10.42.11.0/24"]

  validation {
    condition     = length(var.private_subnet_cidrs) == 2
    error_message = "Provide exactly two private subnet CIDRs."
  }
}

variable "database_subnet_cidrs" {
  description = "CIDR blocks for the private database subnets."
  type        = list(string)
  default     = ["10.42.20.0/24", "10.42.21.0/24"]

  validation {
    condition     = length(var.database_subnet_cidrs) == 2
    error_message = "Provide exactly two database subnet CIDRs."
  }
}

variable "container_port" {
  description = "Port exposed by the ASP.NET container."
  type        = number
  default     = 8080
}

variable "container_cpu" {
  description = "Fargate task CPU units."
  type        = number
  default     = 512
}

variable "container_memory" {
  description = "Fargate task memory in MiB."
  type        = number
  default     = 1024
}

variable "desired_count" {
  description = "Desired ECS task count."
  type        = number
  default     = 1
}

variable "health_check_path" {
  description = "HTTP health check path for the API."
  type        = string
  default     = "/health"
}

variable "image_tag" {
  description = "ECR image tag deployed to ECS."
  type        = string
  default     = "latest"
}

variable "certificate_arn" {
  description = "Optional ACM certificate ARN for HTTPS on the ALB."
  type        = string
  default     = null
}

variable "route53_zone_id" {
  description = "Optional Route53 hosted zone ID for creating an API record."
  type        = string
  default     = null
}

variable "api_domain_name" {
  description = "Optional DNS name for the API ALB alias record."
  type        = string
  default     = null
}

variable "database_mode" {
  description = "Use external to keep Railway Postgres during migration, or rds to run on AWS Postgres."
  type        = string
  default     = "external"

  validation {
    condition     = contains(["external", "rds"], var.database_mode)
    error_message = "database_mode must be either external or rds."
  }
}

variable "external_database_url" {
  description = "Existing Railway or other Postgres URL used when database_mode is external."
  type        = string
  default     = null
  sensitive   = true

  validation {
    condition     = var.database_mode != "external" || (var.external_database_url != null && length(trimspace(var.external_database_url)) > 0)
    error_message = "external_database_url is required when database_mode is external."
  }
}

variable "db_name" {
  description = "RDS database name when database_mode is rds."
  type        = string
  default     = "staxs_wallet"
}

variable "db_username" {
  description = "RDS database master username when database_mode is rds."
  type        = string
  default     = "staxs_admin"
}

variable "db_port" {
  description = "Postgres port."
  type        = number
  default     = 5432
}

variable "db_instance_class" {
  description = "RDS instance size when database_mode is rds."
  type        = string
  default     = "db.t4g.micro"
}

variable "db_allocated_storage" {
  description = "RDS allocated storage in GiB."
  type        = number
  default     = 20
}

variable "db_backup_retention_period" {
  description = "Automated backup retention for RDS."
  type        = number
  default     = 7
}

variable "db_multi_az" {
  description = "Enable Multi-AZ for production-grade RDS."
  type        = bool
  default     = false
}

variable "db_skip_final_snapshot" {
  description = "Skip final snapshot on RDS deletion."
  type        = bool
  default     = false
}

variable "db_final_snapshot_identifier" {
  description = "Optional explicit final snapshot identifier used when db_skip_final_snapshot is false."
  type        = string
  default     = null
}

variable "jwt_issuer" {
  description = "JWT issuer used by the API."
  type        = string
  default     = "StaxsWallet"
}

variable "jwt_secret_key" {
  description = "Optional existing JWT secret to preserve token compatibility during migration. Leave empty to generate a new one."
  type        = string
  default     = ""
  sensitive   = true
}

variable "jwt_audience" {
  description = "JWT audience used by the API."
  type        = string
  default     = "StaxsWalletUsers"
}

variable "jwt_expires_in_minutes" {
  description = "JWT lifetime in minutes."
  type        = number
  default     = 60
}

variable "google_client_id" {
  description = "Optional Google OAuth web client ID for backend token verification parity with Railway."
  type        = string
  default     = ""
}

variable "cors_origins" {
  description = "Comma-separated CORS origins passed to the container."
  type        = string
}

variable "coingecko_api_key" {
  description = "Optional CoinGecko API key."
  type        = string
  default     = ""
  sensitive   = true
}

variable "coingecko_base_url" {
  description = "CoinGecko API base URL."
  type        = string
  default     = "https://api.coingecko.com/api/v3"
}

variable "coingecko_api_key_header" {
  description = "CoinGecko API key header name."
  type        = string
  default     = "x-cg-demo-api-key"
}

variable "log_retention_in_days" {
  description = "CloudWatch log retention for ECS logs."
  type        = number
  default     = 14
}

variable "tags" {
  description = "Additional tags applied to all supported resources."
  type        = map(string)
  default     = {}
}
