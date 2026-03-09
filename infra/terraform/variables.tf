variable "environment" {
  description = "Environment name (dev, staging, prod)"
  type        = string
  default     = "dev"
}

variable "location" {
  description = "Azure region"
  type        = string
  default     = "East US"
}

variable "sql_admin_login" {
  description = "SQL Server admin username"
  type        = string
  sensitive   = true
}

variable "sql_admin_password" {
  description = "SQL Server admin password"
  type        = string
  sensitive   = true
}

variable "sql_sku" {
  description = "Azure SQL Database SKU"
  type        = string
  default     = "S0"  # Standard tier, cheapest for dev
}

variable "app_service_sku" {
  description = "App Service Plan SKU"
  type        = string
  default     = "B1"  # Basic tier for dev
}

variable "entra_tenant_id" {
  description = "Microsoft Entra (Azure AD) Tenant ID"
  type        = string
}

variable "entra_api_client_id" {
  description = "Entra App Registration Client ID for the API"
  type        = string
}

variable "entra_admin_email" {
  description = "Entra admin email for SQL Server AAD admin"
  type        = string
}

variable "entra_admin_object_id" {
  description = "Entra admin Object ID for SQL Server AAD admin"
  type        = string
}

variable "cors_origins" {
  description = "Allowed CORS origins for the API"
  type        = list(string)
  default     = ["http://localhost:4200"]
}
