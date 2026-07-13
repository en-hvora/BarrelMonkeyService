using BarrelMonkey.Api.Models;
using BarrelMonkey.Api.Persistence;
using BarrelMonkey.Api.Validation;

namespace BarrelMonkey.Api;

public static class BarrelEndpoints
{
    public static void MapBarrelEndpoints(this IEndpointRouteBuilder api)
    {
        api.MapGet("/barrels", async (IDataStore store, CancellationToken cancellationToken) =>
        {
            var data = await store.ReadAsync(cancellationToken);
            return Results.Ok(data.Barrels.Select(barrel => ToBarrelResponse(barrel, data.Monkeys)));
        });

        api.MapGet("/barrels/{id:guid}", async Task<IResult> (
            Guid id,
            IDataStore store,
            CancellationToken cancellationToken) =>
        {
            var data = await store.ReadAsync(cancellationToken);
            var barrel = data.Barrels.SingleOrDefault(item => item.Id == id);

            return barrel is null
                ? Results.NotFound()
                : Results.Ok(ToBarrelDetailsResponse(barrel, data.Monkeys));
        });

        api.MapPost("/barrels", async Task<IResult> (
            CreateBarrelRequest request,
            IDataStore store,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
        {
            var logger = loggerFactory.CreateLogger("BarrelEndpoints");
            var validation = BarrelValidator.Validate(request);
            if (!validation.IsValid)
            {
                logger.LogWarning("Create barrel request failed validation: {ValidationErrors}",
                    string.Join("; ", validation.Errors));

                return Results.BadRequest(new { errors = validation.Errors });
            }

            var now = DateTimeOffset.UtcNow;
            var barrel = new Barrel
            {
                Id = Guid.NewGuid(),
                Name = request.Name.Trim(),
                Material = request.Material.Trim(),
                Capacity = request.Capacity,
                CreatedAt = now,
                UpdatedAt = now
            };

            var data = await store.ReadAsync(cancellationToken);
            data.Barrels.Add(barrel);
            await store.SaveAsync(data, cancellationToken);

            logger.LogInformation("Created barrel {BarrelId}", barrel.Id);
            return Results.Created($"/api/barrels/{barrel.Id}", ToBarrelResponse(barrel, data.Monkeys));
        });

        api.MapPut("/barrels/{id:guid}", async Task<IResult> (
            Guid id,
            UpdateBarrelRequest request,
            IDataStore store,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
        {
            var logger = loggerFactory.CreateLogger("BarrelEndpoints");
            var validation = BarrelValidator.Validate(request);
            if (!validation.IsValid)
            {
                logger.LogWarning("Update barrel {BarrelId} request failed validation: {ValidationErrors}",
                    id,
                    string.Join("; ", validation.Errors));

                return Results.BadRequest(new { errors = validation.Errors });
            }

            var data = await store.ReadAsync(cancellationToken);
            var barrel = data.Barrels.SingleOrDefault(item => item.Id == id);
            if (barrel is null)
            {
                logger.LogWarning("Update failed because barrel {BarrelId} was not found", id);
                return Results.NotFound();
            }

            barrel.Name = request.Name.Trim();
            barrel.Material = request.Material.Trim();
            barrel.Capacity = request.Capacity;
            barrel.UpdatedAt = DateTimeOffset.UtcNow;

            await store.SaveAsync(data, cancellationToken);
            logger.LogInformation("Updated barrel {BarrelId}", barrel.Id);
            return Results.Ok(ToBarrelResponse(barrel, data.Monkeys));
        });

        api.MapDelete("/barrels/{id:guid}", async Task<IResult> (
            Guid id,
            IDataStore store,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
        {
            var logger = loggerFactory.CreateLogger("BarrelEndpoints");
            var data = await store.ReadAsync(cancellationToken);
            var barrel = data.Barrels.SingleOrDefault(item => item.Id == id);
            if (barrel is null)
            {
                logger.LogWarning("Delete failed because barrel {BarrelId} was not found", id);
                return Results.NotFound();
            }

            var removedMonkeyCount = data.Monkeys.RemoveAll(monkey => monkey.BarrelId == id);
            data.Barrels.Remove(barrel);
            await store.SaveAsync(data, cancellationToken);

            logger.LogInformation("Deleted barrel {BarrelId} and {RemovedMonkeyCount} related monkeys", id, removedMonkeyCount);
            return Results.NoContent();
        });
    }

    private static BarrelResponse ToBarrelResponse(Barrel barrel, IEnumerable<Monkey> monkeys)
    {
        return new BarrelResponse(
            barrel.Id,
            barrel.Name,
            barrel.Material,
            barrel.Capacity,
            monkeys.Count(monkey => monkey.BarrelId == barrel.Id),
            barrel.CreatedAt,
            barrel.UpdatedAt);
    }

    private static BarrelDetailsResponse ToBarrelDetailsResponse(Barrel barrel, IEnumerable<Monkey> monkeys)
    {
        return new BarrelDetailsResponse(
            barrel.Id,
            barrel.Name,
            barrel.Material,
            barrel.Capacity,
            monkeys.Where(monkey => monkey.BarrelId == barrel.Id).Select(ToMonkeyResponse).ToList(),
            barrel.CreatedAt,
            barrel.UpdatedAt);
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
