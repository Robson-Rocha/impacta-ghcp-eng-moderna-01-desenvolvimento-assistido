using Microsoft.EntityFrameworkCore;
using TrainingCatalog.Application;
using TrainingCatalog.Infrastructure.Persistence;

namespace TrainingCatalog.Infrastructure;

public sealed class EfCoreTrainingStore(TrainingCatalogDbContext context) : ITrainingStore
{
    public bool TryAdd(Training training)
    {
        if (context.Trainings.Any(existing => existing.StartDate == training.StartDate))
        {
            return false;
        }

        context.Trainings.Add(new TrainingRecord
        {
            Id = training.Id,
            Title = training.Title,
            Description = training.Description,
            StartDate = training.StartDate,
            DurationHours = training.DurationHours
        });

        context.SaveChanges();
        return true;
    }

    public IReadOnlyCollection<Training> GetAll() =>
        context.Trainings
            .AsNoTracking()
            .ToArray()
            .Select(ToTraining)
            .ToArray();

    public Training? GetById(Guid id)
    {
        var record = context.Trainings.AsNoTracking().FirstOrDefault(existing => existing.Id == id);
        return record is null ? null : ToTraining(record);
    }

    public UpdateTrainingResult Update(Training training)
    {
        var record = context.Trainings.FirstOrDefault(existing => existing.Id == training.Id);

        if (record is null)
        {
            return UpdateTrainingResult.NotFound;
        }

        if (context.Trainings.Any(existing => existing.Id != training.Id && existing.StartDate == training.StartDate))
        {
            return UpdateTrainingResult.StartDateConflict;
        }

        record.Title = training.Title;
        record.Description = training.Description;
        record.StartDate = training.StartDate;
        record.DurationHours = training.DurationHours;

        context.SaveChanges();
        return UpdateTrainingResult.Updated;
    }

    public bool Delete(Guid id)
    {
        var record = context.Trainings.FirstOrDefault(existing => existing.Id == id);

        if (record is null)
        {
            return false;
        }

        context.Trainings.Remove(record);
        context.SaveChanges();
        return true;
    }

    private static Training ToTraining(TrainingRecord record) =>
        new(record.Id, record.Title, record.Description, record.StartDate, record.DurationHours);
}
