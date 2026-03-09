terraform {
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 4.0"
    }
  }
  backend "azurerm" {
    resource_group_name  = "rg-legaldocs-tfstate"
    storage_account_name = "stlegaldocstfstate"
    container_name       = "tfstate"
    key                  = "legaldocs.tfstate"
  }
}

provider "azurerm" {
  features {}
  resource_provider_registrations = "none"
}

# ─── Resource Group ───────────────────────────────────────────────
resource "azurerm_resource_group" "main" {
  name     = "rg-legaldocs-${var.environment}"
  location = var.location
  tags     = local.tags
}

# ─── Azure SQL Server + Database ──────────────────────────────────
resource "azurerm_mssql_server" "main" {
  name                         = "sql-legaldocs-${var.environment}"
  resource_group_name          = azurerm_resource_group.main.name
  location                     = azurerm_resource_group.main.location
  version                      = "12.0"
  administrator_login          = var.sql_admin_login
  administrator_login_password = var.sql_admin_password

  azuread_administrator {
    login_username = var.entra_admin_email
    object_id      = var.entra_admin_object_id
  }

  tags = local.tags
}

resource "azurerm_mssql_database" "main" {
  name      = "sqldb-legaldocs"
  server_id = azurerm_mssql_server.main.id
  sku_name  = var.sql_sku
  tags      = local.tags
}

# Allow Azure services to access SQL
resource "azurerm_mssql_firewall_rule" "azure_services" {
  name             = "AllowAzureServices"
  server_id        = azurerm_mssql_server.main.id
  start_ip_address = "0.0.0.0"
  end_ip_address   = "0.0.0.0"
}

# ─── Storage Account (Blob Storage for documents) ─────────────────
resource "azurerm_storage_account" "main" {
  name                     = "stlegaldocs${var.environment}"
  resource_group_name      = azurerm_resource_group.main.name
  location                 = azurerm_resource_group.main.location
  account_tier             = "Standard"
  account_replication_type = "LRS"
  min_tls_version          = "TLS1_2"

  blob_properties {
    versioning_enabled = true  # Document versioning
    delete_retention_policy {
      days = 30  # Soft delete for compliance
    }
  }

  tags = local.tags
}

resource "azurerm_storage_container" "documents" {
  name                  = "legal-documents"
  storage_account_id    = azurerm_storage_account.main.id
  container_access_type = "private"
}

# ─── App Service Plan ─────────────────────────────────────────────
resource "azurerm_service_plan" "main" {
  name                = "asp-legaldocs-${var.environment}"
  resource_group_name = azurerm_resource_group.main.name
  location            = azurerm_resource_group.main.location
  os_type             = "Linux"
  sku_name            = var.app_service_sku

  tags = local.tags
}

# ─── App Service (Web API) ────────────────────────────────────────
resource "azurerm_linux_web_app" "api" {
  name                = "app-legaldocs-api-${var.environment}"
  resource_group_name = azurerm_resource_group.main.name
  location            = azurerm_resource_group.main.location
  service_plan_id     = azurerm_service_plan.main.id

  site_config {
    application_stack {
      dotnet_version = "9.0"
    }
    cors {
      allowed_origins = var.cors_origins
    }
    always_on = var.app_service_sku == "F1" ? false : true
  }

  app_settings = {
    "AzureAd__TenantId"             = var.entra_tenant_id
    "AzureAd__ClientId"             = var.entra_api_client_id
    "AzureAd__Instance"             = "https://login.microsoftonline.com/"
    "AzureAd__Audience"             = "api://legaldocs-api"
    "ASPNETCORE_ENVIRONMENT"        = var.environment == "prod" ? "Production" : "Development"
  }

  connection_string {
    name  = "DefaultConnection"
    type  = "SQLAzure"
    value = "Server=tcp:${azurerm_mssql_server.main.fully_qualified_domain_name},1433;Database=${azurerm_mssql_database.main.name};Authentication=Active Directory Default;"
  }

  connection_string {
    name  = "BlobStorage"
    type  = "Custom"
    value = azurerm_storage_account.main.primary_connection_string
  }

  identity {
    type = "SystemAssigned"  # Managed Identity for Azure SQL + Blob access
  }

  tags = local.tags
}

# ─── App Service (Angular SPA - Static Web App alternative) ──────
resource "azurerm_linux_web_app" "web" {
  name                = "app-legaldocs-web-${var.environment}"
  resource_group_name = azurerm_resource_group.main.name
  location            = azurerm_resource_group.main.location
  service_plan_id     = azurerm_service_plan.main.id

  site_config {
    application_stack {
      node_version = "20-lts"
    }
  }

  app_settings = {
    "API_URL" = "https://${azurerm_linux_web_app.api.default_hostname}"
  }

  tags = local.tags
}

# ─── Role Assignment: App Service → SQL (Managed Identity) ───────
# Note: The actual SQL user must be created manually via SQL:
#   CREATE USER [app-legaldocs-api-dev] FROM EXTERNAL PROVIDER;
#   ALTER ROLE db_datareader ADD MEMBER [app-legaldocs-api-dev];
#   ALTER ROLE db_datawriter ADD MEMBER [app-legaldocs-api-dev];

# ─── Role Assignment: App Service → Blob Storage ─────────────────
resource "azurerm_role_assignment" "api_blob_contributor" {
  scope                = azurerm_storage_account.main.id
  role_definition_name = "Storage Blob Data Contributor"
  principal_id         = azurerm_linux_web_app.api.identity[0].principal_id
}

# ─── Locals ───────────────────────────────────────────────────────
locals {
  tags = {
    Environment = var.environment
    Project     = "LegalDocs"
    ManagedBy   = "Terraform"
  }
}
