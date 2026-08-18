using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using TrainingCatalog.Api.Trainings;

namespace TrainingCatalog.Api.Tests;

public sealed class TrainingListingTests
{
    [Fact]
    public async Task EmptyCatalogReturnsOkWithEmptyCollection()
    {
        using var database = new SqliteTrainingDatabase();
        await using var dbContext = database.CreateDbContext();

        var result = await TrainingEndpoints.List(dbContext);

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.Empty(result.Value!);
    }

    [Fact]
    public async Task CatalogWithCreatedTrainingReturnsOkContainingTraining()
    {
        using var database = new SqliteTrainingDatabase();
        await using var creationContext = database.CreateDbContext();
        var request = new CreateTrainingRequest(
            "Introdução ao C#",
            "Fundamentos da linguagem C#",
            new DateOnly(2026, 9, 15),
            8);
        var creationResult = await TrainingEndpoints.Create(request, creationContext);
        var created = Assert.IsType<Created<Training>>(creationResult.Result);

        await using var listingContext = database.CreateDbContext();
        var result = await TrainingEndpoints.List(listingContext);

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.Contains(created.Value, result.Value!);
    }
}