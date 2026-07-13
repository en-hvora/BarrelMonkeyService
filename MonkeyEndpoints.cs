using BarrelMonkey.Api.Models;
using BarrelMonkey.Api.Persistence;
using BarrelMonkey.Api.Validation;

namespace BarrelMonkey.Api;

public static class MonkeyEndpoints
{
    public static void MapMonkeyEndpoints(this IEndpointRouteBuilder api)
    {
        api.MapGet("/monkeys", async (Guid? barrelId, IDataStore store, CancellationToken cancellationToken) =>
        {
            var data = await store.ReadAsync(cancellationToken);
            var monkeys = data.Monkeys.AsEnumerable();

            if (barrelId is not null)
            {
                monkeys = monkeys.Where(monkey => monkey.BarrelId == barrelId);
            }

            return Results.Ok(monkeys.Select(ToMonkeyResponse));
        });

        api.MapGet("/monkeys/{id:guid}", async Task<IResult> (
            Guid id,
            IDataStore store,
            CancellationToken cancellationToken) =>
        {
            var data = await store.ReadAsync(cancellationToken);
            var monkey = data.Monkeys.SingleOrDefault(item => item.Id == id);

            return monkey is null
                ? Results.NotFound()
                : Results.Ok(ToMonkeyResponse(monkey));
        });

        api.MapPost("/monkeys", async Task<IResult> (
            CreateMonkeyRequest request,
            IDataStore store,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
        {
            var logger = loggerFactory.CreateLogger("MonkeyEndpoints");
            var validation = MonkeyValidator.Validate(request);
            if (!validation.IsValid)
            {
                logger.LogWarning("Create monkey request failed validation: {ValidationErrors}",
                    string.Join("; ", validation.Errors));

                return Results.BadRequest(new { errors = validation.Errors });
            }

            var data = await store.ReadAsync(cancellationToken);
            if (data.Barrels.All(barrel => barrel.Id != request.BarrelId))
            {
                logger.LogWarning("Create monkey failed because barrel {BarrelId} was not found", request.BarrelId);
                return Results.NotFound(new { error = "BarrelId does not exist." });
            }

            var now = DateTimeOffset.UtcNow;
            var monkey = new Monkey
            {
                Id = Guid.NewGuid(),
                BarrelId = request.BarrelId,
                Name = request.Name.Trim(),
                Species = request.Species.Trim(),
                Age = request.Age,
                CreatedAt = now,
                UpdatedAt = now
            };

            data.Monkeys.Add(monkey);
            await store.SaveAsync(data, cancellationToken);

            logger.LogInformation("Created monkey {MonkeyId} in barrel {BarrelId}", monkey.Id, monkey.BarrelId);
            return Results.Created($"/api/monkeys/{monkey.Id}", ToMonkeyResponse(monkey));
        });

        api.MapPut("/monkeys/{id:guid}", async Task<IResult> (
            Guid id,
            UpdateMonkeyRequest request,
            IDataStore store,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
        {
            var logger = loggerFactory.CreateLogger("MonkeyEndpoints");
            var validation = MonkeyValidator.Validate(request);
            if (!validation.IsValid)
            {
                logger.LogWarning("Update monkey {MonkeyId} request failed validation: {ValidationErrors}",
                    id,
                    string.Join("; ", validation.Errors));

                return Results.BadRequest(new { errors = validation.Errors });
            }

            var data = await store.ReadAsync(cancellationToken);
            var monkey = data.Monkeys.SingleOrDefault(item => item.Id == id);
            if (monkey is null)
            {
                logger.LogWarning("Update failed because monkey {MonkeyId} was not found", id);
                return Results.NotFound(new { error = "Monkey was not found." });
            }

            if (data.Barrels.All(barrel => barrel.Id != request.BarrelId))
            {
                logger.LogWarning("Update monkey {MonkeyId} failed because barrel {BarrelId} was not found",
                    id,
                    request.BarrelId);

                return Results.NotFound(new { error = "BarrelId does not exist." });
            }

            monkey.BarrelId = request.BarrelId;
            monkey.Name = request.Name.Trim();
            monkey.Species = request.Species.Trim();
            monkey.Age = request.Age;
            monkey.UpdatedAt = DateTimeOffset.UtcNow;

            await store.SaveAsync(data, cancellationToken);
            logger.LogInformation("Updated monkey {MonkeyId}", monkey.Id);
            return Results.Ok(ToMonkeyResponse(monkey));
        });

        api.MapDelete("/monkeys/{id:guid}", async Task<IResult> (
            Guid id,
            IDataStore store,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
        {
            var logger = loggerFactory.CreateLogger("MonkeyEndpoints");
            var data = await store.ReadAsync(cancellationToken);
            var monkey = data.Monkeys.SingleOrDefault(item => item.Id == id);
            if (monkey is null)
            {
                logger.LogWarning("Delete failed because monkey {MonkeyId} was not found", id);
                return Results.NotFound();
            }

            data.Monkeys.Remove(monkey);
            await store.SaveAsync(data, cancellationToken);

            logger.LogInformation("Deleted monkey {MonkeyId}", id);
            return Results.NoContent();
        });
    }

    private static MonkeyResponse ToMonkeyResponse(Monkey monkey)
    {
        return new MonkeyResponse(
            monkey.Id,
            monkey.BarrelId,
            monkey.Name,
            monkey.Species,
            monkey.Age,
            monkey.CreatedAt,
            monkey.UpdatedAt);
    }

}
