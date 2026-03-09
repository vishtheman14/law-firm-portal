using LegalDocs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LegalDocs.Infrastructure.Data;

public class LegalDocsDbContext : DbContext
{
    public LegalDocsDbContext(DbContextOptions<LegalDocsDbContext> options) : base(options) { }

    public DbSet<Matter> Matters => Set<Matter>();
    public DbSet<Document> Documents => Set<Document>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Matter>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MatterNumber).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.MatterNumber).IsUnique();
            entity.Property(e => e.Title).HasMaxLength(500).IsRequired();
            entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.ResponsibleAttorney).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);

            entity.HasMany(e => e.Documents)
                  .WithOne(d => d.Matter)
                  .HasForeignKey(d => d.MatterId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileName).HasMaxLength(500).IsRequired();
            entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
            entity.Property(e => e.BlobPath).HasMaxLength(1000).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.UploadedBy).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Category).HasConversion<string>().HasMaxLength(30);
            entity.HasIndex(e => e.MatterId);
        });
    }
}
