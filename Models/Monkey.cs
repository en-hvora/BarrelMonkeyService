using System.ComponentModel.DataAnnotations;

namespace BarrelMonkey.Api.Models;

public sealed class Monkey
{
    
    public Guid Id { get; set; }
    public Guid BarrelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public int Age { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
