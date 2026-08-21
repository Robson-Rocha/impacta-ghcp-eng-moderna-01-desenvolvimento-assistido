namespace TrainingCatalog.Infrastructure.Persistence;

internal sealed class TrainingRecord
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public int DurationHours { get; set; }
}
