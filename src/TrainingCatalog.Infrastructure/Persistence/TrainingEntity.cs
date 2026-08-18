namespace TrainingCatalog.Infrastructure.Persistence;

public sealed class TrainingEntity
{
    public Guid Id { get; set; }

    public required string Title { get; set; }

    public required string Description { get; set; }

    public DateOnly StartDate { get; set; }

    public int DurationHours { get; set; }
}