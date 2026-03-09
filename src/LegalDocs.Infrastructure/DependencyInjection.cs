using Azure.Storage.Blobs;
using LegalDocs.Application.Interfaces;
using LegalDocs.Application.Services;
using LegalDocs.Infrastructure.Data;
using LegalDocs.Infrastructure.Repositories;
using LegalDocs.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LegalDocs.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Azure SQL via EF Core
        services.AddDbContext<LegalDocsDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(LegalDocsDbContext).Assembly.FullName)));

        // Azure Blob Storage
        services.AddSingleton(_ =>
            new BlobServiceClient(configuration.GetConnectionString("BlobStorage")));

        // Repositories
        services.AddScoped<IMatterRepository, MatterRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IBlobStorageService, BlobStorageService>();

        // Application services
        services.AddScoped<MatterService>();
        services.AddScoped<DocumentService>();

        return services;
    }
}
