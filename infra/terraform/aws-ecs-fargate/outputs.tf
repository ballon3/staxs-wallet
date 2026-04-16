output "alb_dns_name" {
  description = "Public DNS name of the API load balancer."
  value       = aws_lb.api.dns_name
}

output "api_url" {
  description = "HTTP or HTTPS URL for the API endpoint."
  value       = var.api_domain_name != null ? format("%s://%s", var.certificate_arn != null ? "https" : "http", var.api_domain_name) : format("%s://%s", var.certificate_arn != null ? "https" : "http", aws_lb.api.dns_name)
}

output "ecr_repository_url" {
  description = "ECR repository URL for the API image."
  value       = aws_ecr_repository.api.repository_url
}

output "ecs_cluster_name" {
  description = "ECS cluster name."
  value       = aws_ecs_cluster.main.name
}

output "ecs_service_name" {
  description = "ECS service name."
  value       = aws_ecs_service.api.name
}

output "runtime_secret_arn" {
  description = "Secrets Manager ARN storing the runtime secrets."
  value       = aws_secretsmanager_secret.app.arn
}

output "database_endpoint" {
  description = "RDS endpoint when database_mode is rds."
  value       = var.database_mode == "rds" ? aws_db_instance.postgres[0].address : null
}
