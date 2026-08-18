using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TrainingCatalog.Infrastructure.Persistence;

namespace TrainingCatalog.Api.Tests;

internal sealed class SqliteTrainingDatabase : IDisposable
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");

    public SqliteConnection Connection => connection;

    public SqliteTrainingDatabase()
    {
        connection.Open();

        using var dbContext = CreateDbContext();
        dbContext.Database.EnsureCreated();
    }

    public TrainingCatalogDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<TrainingCatalogDbContext>()
            .UseSqlite(connection)
            .Options;

        return new TrainingCatalogDbContext(options);
    }

    public void Dispose() => connection.Dispose();
}