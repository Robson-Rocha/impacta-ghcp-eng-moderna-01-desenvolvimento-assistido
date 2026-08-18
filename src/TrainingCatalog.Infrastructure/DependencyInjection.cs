using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TrainingCatalog.Infrastructure.Persistence;

namespace TrainingCatalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTrainingCatalogInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        return services.AddTrainingCatalogInfrastructure(
            options => options.UseSqlite(connectionString));
    }

    public static IServiceCollection AddTrainingCatalogInfrastructure(
        this IServiceCollection services,
        Action<DbContextOptionsBuilder> configureDatabase)
    {
        ArgumentNullException.ThrowIfNull(configureDatabase);

        services.AddDbContext<TrainingCatalogDbContext>(configureDatabase);
        return services;
    }
}