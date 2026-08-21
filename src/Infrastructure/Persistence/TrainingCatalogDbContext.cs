using Microsoft.EntityFrameworkCore;

namespace TrainingCatalog.Infrastructure.Persistence;

public sealed class TrainingCatalogDbContext(DbContextOptions<TrainingCatalogDbContext> options) : DbContext(options)
{
    internal DbSet<TrainingRecord> Trainings => Set<TrainingRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var training = modelBuilder.Entity<TrainingRecord>();

        training.ToTable("Trainings");
        training.HasKey(record => record.Id);
        training.Property(record => record.Title).IsRequired().HasMaxLength(200);
        training.Property(record => record.Description).IsRequired().HasMaxLength(2000);
        training.Property(record => record.StartDate).IsRequired();
        training.Property(record => record.DurationHours).IsRequired();
        training.HasIndex(record => record.StartDate).IsUnique();
    }
}
