using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TrainingCatalog.Application;

namespace TrainingCatalog.Api.Tests;

public sealed class TrainingCatalogPersistenceFlowTests
{
    [Fact]
    public async Task AllEndpointsShareTheSamePersistedSource()
    {
        using var factory = new TrainingCatalogApiFactory();
        using var client = factory.CreateClient();

        var initialListing = await client.GetAsync("/api/trainings");
        Assert.Equal(HttpStatusCode.OK, initialListing.StatusCode);
        Assert.Empty((await initialListing.Content.ReadFromJsonAsync<Training[]>())!);

        var creationRequest = new CreateTrainingRequest(
            "Fundamentos de C#",
            "Introdução ao C#",
            "2026-09-15",
            8);
        var creationResponse = await client.PostAsJsonAsync("/api/trainings", creationRequest);

        Assert.Equal(HttpStatusCode.Created, creationResponse.StatusCode);
        var createdTraining = await creationResponse.Content.ReadFromJsonAsync<Training>();
        Assert.NotNull(createdTraining);
        Assert.NotEqual(Guid.Empty, createdTraining.Id);
        Assert.Equal($"/api/trainings/{createdTraining.Id}", creationResponse.Headers.Location?.ToString());

        var retrievalAfterCreation = await client.GetAsync($"/api/trainings/{createdTraining.Id}");
        Assert.Equal(HttpStatusCode.OK, retrievalAfterCreation.StatusCode);
        var persistedTraining = await retrievalAfterCreation.Content.ReadFromJsonAsync<Training>();
        Assert.NotNull(persistedTraining);
        Assert.Equal(createdTraining.Id, persistedTraining.Id);
        Assert.Equal(creationRequest.Title, persistedTraining.Title);
        Assert.Equal(creationRequest.Description, persistedTraining.Description);
        Assert.Equal(DateOnly.Parse(creationRequest.StartDate!), persistedTraining.StartDate);
        Assert.Equal(creationRequest.DurationHours, persistedTraining.DurationHours);

        var updateRequest = new CreateTrainingRequest(
            "C# Avançado",
            "Tópicos avançados de C#",
            "2026-09-16",
            16);
        var updateResponse = await client.PutAsJsonAsync($"/api/trainings/{createdTraining.Id}", updateRequest);

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updatedTraining = await updateResponse.Content.ReadFromJsonAsync<Training>();
        Assert.NotNull(updatedTraining);
        Assert.Equal(createdTraining.Id, updatedTraining.Id);

        var retrievalAfterUpdate = await client.GetAsync($"/api/trainings/{createdTraining.Id}");
        Assert.Equal(HttpStatusCode.OK, retrievalAfterUpdate.StatusCode);
        var rereadTraining = await retrievalAfterUpdate.Content.ReadFromJsonAsync<Training>();
        Assert.NotNull(rereadTraining);
        Assert.Equal(createdTraining.Id, rereadTraining.Id);
        Assert.Equal(updateRequest.Title, rereadTraining.Title);
        Assert.Equal(updateRequest.Description, rereadTraining.Description);
        Assert.Equal(DateOnly.Parse(updateRequest.StartDate!), rereadTraining.StartDate);
        Assert.Equal(updateRequest.DurationHours, rereadTraining.DurationHours);

        // A atualização não pode ter inserido um segundo registro.
        var listingAfterUpdate = await client.GetAsync("/api/trainings");
        var singleTraining = Assert.Single((await listingAfterUpdate.Content.ReadFromJsonAsync<Training[]>())!);
        Assert.Equal(createdTraining.Id, singleTraining.Id);

        var deletionResponse = await client.DeleteAsync($"/api/trainings/{createdTraining.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deletionResponse.StatusCode);

        var retrievalAfterDeletion = await client.GetAsync($"/api/trainings/{createdTraining.Id}");
        Assert.Equal(HttpStatusCode.NotFound, retrievalAfterDeletion.StatusCode);

        var listingAfterDeletion = await client.GetAsync("/api/trainings");
        Assert.Empty((await listingAfterDeletion.Content.ReadFromJsonAsync<Training[]>())!);

        var invalidResponse = await client.PostAsJsonAsync(
            "/api/trainings",
            creationRequest with { Title = "" });

        Assert.Equal(HttpStatusCode.BadRequest, invalidResponse.StatusCode);
        using var error = JsonDocument.Parse(await invalidResponse.Content.ReadAsStringAsync());
        Assert.True(error.RootElement.GetProperty("errors").TryGetProperty("title", out _));
    }
}
