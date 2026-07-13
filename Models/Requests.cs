namespace BarrelMonkey.Api.Models;

public sealed record CreateBarrelRequest(string Name, string Material, int Capacity);

public sealed record UpdateBarrelRequest(string Name, string Material, int Capacity);

public sealed record CreateMonkeyRequest(Guid BarrelId, string Name, string Species, int Age);

public sealed record UpdateMonkeyRequest(Guid BarrelId, string Name, string Species, int Age);
