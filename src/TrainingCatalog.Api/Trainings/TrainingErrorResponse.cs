namespace TrainingCatalog.Api.Trainings;

public sealed record TrainingErrorResponse(Dictionary<string, string[]> Errors);