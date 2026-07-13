namespace BarrelMonkey.Api.Validation;

public sealed class ValidationResult
{
    public List<string> Errors { get; } = [];
    public bool IsValid => Errors.Count == 0;

    public void AddError(string message)
    {
        Errors.Add(message);
    }
}
