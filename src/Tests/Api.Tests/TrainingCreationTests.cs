using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TrainingCatalog.Application;

namespace TrainingCatalog.Api.Tests;

public sealed class TrainingCreationTests : IClassFixture<TrainingCatalogApiFactory>
{
    private readonly HttpClient client;

    public TrainingCreationTests(TrainingCatalogApiFactory factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task ReturnsConflictWhenStartDateAlreadyExists()
    {
        var request = new CreateTrainingRequest(
            "Fundamentos de C#",
            "Introdução ao C#",
            "2026-09-15",
            8);

        var firstResponse = await client.PostAsJsonAsync("/api/trainings", request);
        var secondResponse = await client.PostAsJsonAsync(
            "/api/trainings",
            request with { Title = "C# Avançado" });

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);

        using var error = JsonDocument.Parse(await secondResponse.Content.ReadAsStringAsync());
        Assert.Equal(
            "Já existe um treinamento com esta data de início.",
            error.RootElement.GetProperty("errors").GetProperty("startDate")[0].GetString());
    }

    [Fact]
    public async Task ReturnsBadRequestWhenStartDateIsInThePast()
    {
        var request = new CreateTrainingRequest(
            "Fundamentos de C#",
            "Introdução ao C#",
            DateOnly.FromDateTime(DateTime.Today).AddDays(-1).ToString("yyyy-MM-dd"),
            8);

        var response = await client.PostAsJsonAsync("/api/trainings", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var error = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(
            "A data de início deve ser hoje ou uma data futura.",
            error.RootElement.GetProperty("errors").GetProperty("startDate")[0].GetString());
    }
}