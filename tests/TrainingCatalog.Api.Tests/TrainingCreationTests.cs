using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TrainingCatalog.Api.Trainings;

namespace TrainingCatalog.Api.Tests;

public sealed class TrainingCreationTests
{
    [Fact]
    public async Task ValidRequestReturnsCreatedAndStoresTraining()
    {
        using var database = new SqliteTrainingDatabase();
        await using var dbContext = database.CreateDbContext();
        var request = new CreateTrainingRequest(
            "Introdução ao C#",
            "Fundamentos da linguagem C#",
            new DateOnly(2026, 9, 15),
            8);

        var result = await TrainingEndpoints.Create(request, dbContext);
        var created = Assert.IsType<Created<Training>>(result.Result);

        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
        Assert.NotEqual(Guid.Empty, created.Value!.Id);
        Assert.Equal(request.Title, created.Value.Title);
        Assert.Equal($"/api/trainings/{created.Value.Id}", created.Location);

        await using var verificationContext = database.CreateDbContext();
        var stored = await verificationContext.Trainings.SingleAsync(
            training => training.Id == created.Value.Id);
        Assert.Equal(created.Value.Title, stored.Title);
        Assert.Equal(created.Value.StartDate, stored.StartDate);
    }

    [Fact]
    public async Task MissingTitleReturnsValidationProblemAndDoesNotStoreTraining()
    {
        using var database = new SqliteTrainingDatabase();
        await using var dbContext = database.CreateDbContext();
        var request = new CreateTrainingRequest(
            "",
            "Introdução ao C#",
            new DateOnly(2026, 9, 15),
            8);

        var result = await TrainingEndpoints.Create(request, dbContext);
        var problem = Assert.IsType<ValidationProblem>(result.Result);

        Assert.Equal(StatusCodes.Status400BadRequest, problem.StatusCode);
        Assert.Equal(["O título é obrigatório."], problem.ProblemDetails.Errors["title"]);
        Assert.Empty(await dbContext.Trainings.ToArrayAsync());
    }

    [Fact]
    public async Task DuplicateStartDateReturnsConflictAndDoesNotReplaceStoredTraining()
    {
        using var database = new SqliteTrainingDatabase();
        await using var dbContext = database.CreateDbContext();
        var startDate = new DateOnly(2026, 9, 15);
        var firstRequest = new CreateTrainingRequest(
            "Introdução ao C#",
            "Fundamentos da linguagem C#",
            startDate,
            8);
        var duplicateRequest = new CreateTrainingRequest(
            "ASP.NET Core",
            "Desenvolvimento de APIs",
            startDate,
            12);

        var firstResult = await TrainingEndpoints.Create(firstRequest, dbContext);
        var firstCreated = Assert.IsType<Created<Training>>(firstResult.Result);
        var duplicateResult = await TrainingEndpoints.Create(duplicateRequest, dbContext);
        var statusResult = Assert.IsAssignableFrom<IStatusCodeHttpResult>(duplicateResult.Result);

        Assert.Equal(StatusCodes.Status409Conflict, statusResult.StatusCode);

        var valueResult = Assert.IsAssignableFrom<IValueHttpResult>(duplicateResult.Result);
        var response = JsonSerializer.SerializeToElement(valueResult.Value, JsonSerializerOptions.Web);
        var startDateErrors = response.GetProperty("errors").GetProperty("startDate");

        Assert.Equal("Já existe um treinamento com esta data de início.", startDateErrors[0].GetString());

        await using var verificationContext = database.CreateDbContext();
        var stored = await verificationContext.Trainings.SingleAsync();
        Assert.Equal(firstCreated.Value!.Id, stored.Id);
        Assert.Equal(firstCreated.Value.Title, stored.Title);
    }
}