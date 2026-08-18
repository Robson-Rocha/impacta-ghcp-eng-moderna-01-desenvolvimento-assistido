using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TrainingCatalog.Infrastructure;
using TrainingCatalog.Infrastructure.Persistence;

namespace TrainingCatalog.Api.Tests;

public sealed class InfrastructureConfigurationTests
{
    [Fact]
    public void ResolvesDbContextWithSqliteProvider()
    {
        using var database = new SqliteTrainingDatabase();
        var services = new ServiceCollection();
        services.AddTrainingCatalogInfrastructure(
            options => options.UseSqlite(database.Connection));

        using var serviceProvider = services.BuildServiceProvider();
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TrainingCatalogDbContext>();

        Assert.True(dbContext.Database.IsSqlite());
    }
}