using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TrainingCatalog.Infrastructure.Persistence;

namespace TrainingCatalog.Api.Tests;

/// <summary>Sobe a API com um banco SQLite em memória vazio, exclusivo da instância.</summary>
public sealed class TrainingCatalogApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");

    public TrainingCatalogApiFactory() => connection.Open();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var registrations = services
                .Where(descriptor =>
                    descriptor.ServiceType == typeof(DbContextOptions<TrainingCatalogDbContext>) ||
                    descriptor.ServiceType == typeof(TrainingCatalogDbContext) ||
                    descriptor.ServiceType.FullName?.StartsWith(
                        "Microsoft.EntityFrameworkCore.IDbContextOptionsConfiguration",
                        StringComparison.Ordinal) == true)
                .ToArray();

            foreach (var registration in registrations)
            {
                services.Remove(registration);
            }

            services.AddDbContext<TrainingCatalogDbContext>(options => options.UseSqlite(connection));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<TrainingCatalogDbContext>().Database.EnsureCreated();

        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            connection.Dispose();
        }
    }
}
