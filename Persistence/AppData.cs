using BarrelMonkey.Api.Models;

namespace BarrelMonkey.Api.Persistence;

public sealed class AppData
{
    public List<Barrel> Barrels { get; set; } = [];
    public List<Monkey> Monkeys { get; set; } = [];
}
