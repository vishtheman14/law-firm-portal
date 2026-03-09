output "resource_group_name" {
  value = azurerm_resource_group.main.name
}

output "sql_server_fqdn" {
  value = azurerm_mssql_server.main.fully_qualified_domain_name
}

output "sql_database_name" {
  value = azurerm_mssql_database.main.name
}

output "storage_account_name" {
  value = azurerm_storage_account.main.name
}

output "api_app_url" {
  value = "https://${azurerm_linux_web_app.api.default_hostname}"
}

output "web_app_url" {
  value = "https://${azurerm_linux_web_app.web.default_hostname}"
}

output "api_managed_identity_id" {
  value       = azurerm_linux_web_app.api.identity[0].principal_id
  description = "Use this to grant SQL access: CREATE USER [app-legaldocs-api-dev] FROM EXTERNAL PROVIDER"
}
