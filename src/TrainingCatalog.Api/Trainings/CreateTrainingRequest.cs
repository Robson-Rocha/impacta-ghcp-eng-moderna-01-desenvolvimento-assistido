namespace TrainingCatalog.Api.Trainings;

public sealed record CreateTrainingRequest(
    string? Title,
    string? Description,
    DateOnly? StartDate,
    int? DurationHours);