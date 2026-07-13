namespace BarrelMonkey.Api.Models;

public sealed record BarrelResponse(
    Guid Id,
    string Name,
    string Material,
    int Capacity,
    int MonkeyCount,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record MonkeyResponse(
    Guid Id,
    Guid BarrelId,
    string Name,
    string Species,
    int Age,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record BarrelDetailsResponse(
    Guid Id,
    string Name,
    string Material,
    int Capacity,
    IReadOnlyList<MonkeyResponse> Monkeys,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
