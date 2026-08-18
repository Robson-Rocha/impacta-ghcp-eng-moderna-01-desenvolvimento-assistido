using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using TrainingCatalog.Infrastructure.Persistence;

namespace TrainingCatalog.Api.Trainings;

public static class TrainingEndpoints
{
    public static IEndpointRouteBuilder MapTrainingEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/trainings", List)
            .WithName("ListTrainings")
            .WithTags("Trainings")
            .WithSummary("Lista os treinamentos")
            .Produces<IReadOnlyCollection<Training>>(StatusCodes.Status200OK);

        endpoints.MapPost("/api/trainings", Create)
            .WithName("CreateTraining")
            .WithTags("Trainings")
            .WithSummary("Cria um treinamento")
            .Produces<Training>(StatusCodes.Status201Created)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .Produces<TrainingErrorResponse>(StatusCodes.Status409Conflict);

        return endpoints;
    }

    public static async Task<Results<Created<Training>, ValidationProblem, Conflict<TrainingErrorResponse>>> Create(
        CreateTrainingRequest request,
        TrainingCatalogDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        var errors = Validate(request);
        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        var entity = new TrainingEntity
        {
            Id = Guid.NewGuid(),
            Title = request.Title!,
            Description = request.Description!,
            StartDate = request.StartDate!.Value,
            DurationHours = request.DurationHours!.Value
        };

        dbContext.Trainings.Add(entity);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is SqliteException
            {
                SqliteErrorCode: 19,
                SqliteExtendedErrorCode: 2067
            })
        {
            return TypedResults.Conflict(new TrainingErrorResponse(
                new Dictionary<string, string[]>
                {
                    ["startDate"] = ["Já existe um treinamento com esta data de início."]
                }));
        }

        var training = ToResponse(entity);
        return TypedResults.Created($"/api/trainings/{training.Id}", training);
    }

    public static async Task<Ok<IReadOnlyCollection<Training>>> List(
        TrainingCatalogDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        var trainings = await dbContext.Trainings
            .AsNoTracking()
            .Select(entity => new Training(
                entity.Id,
                entity.Title,
                entity.Description,
                entity.StartDate,
                entity.DurationHours))
            .ToArrayAsync(cancellationToken);

        return TypedResults.Ok<IReadOnlyCollection<Training>>(trainings);
    }

    private static Training ToResponse(TrainingEntity entity) =>
        new(
            entity.Id,
            entity.Title,
            entity.Description,
            entity.StartDate,
            entity.DurationHours);

    private static Dictionary<string, string[]> Validate(CreateTrainingRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            errors["title"] = ["O título é obrigatório."];
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            errors["description"] = ["A descrição é obrigatória."];
        }

        if (request.StartDate is null)
        {
            errors["startDate"] = ["A data de início é obrigatória."];
        }

        if (request.DurationHours is null or <= 0)
        {
            errors["durationHours"] = ["A carga horária deve ser maior que zero."];
        }

        return errors;
    }
}