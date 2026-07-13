using BarrelMonkey.Api.Models;

namespace BarrelMonkey.Api.Validation;

public static class MonkeyValidator
{
    public static ValidationResult Validate(CreateMonkeyRequest request)
    {
        return Validate(request.BarrelId, request.Name, request.Species, request.Age);
    }

    public static ValidationResult Validate(UpdateMonkeyRequest request)
    {
        return Validate(request.BarrelId, request.Name, request.Species, request.Age);
    }

    private static ValidationResult Validate(Guid barrelId, string name, string species, int age)
    {
        var result = new ValidationResult();

        if (barrelId == Guid.Empty)
        {
            result.AddError("BarrelId is required.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            result.AddError("Name is required.");
        }
        else if (name.Length > 100)
        {
            result.AddError("Name cannot be longer than 100 characters.");
        }

        if (string.IsNullOrWhiteSpace(species))
        {
            result.AddError("Species is required.");
        }
        else if (species.Length > 100)
        {
            result.AddError("Species cannot be longer than 100 characters.");
        }

        if (age < 0)
        {
            result.AddError("Age cannot be negative.");
        }
        else if (age > 80)
        {
            result.AddError("Age cannot be greater than 80.");
        }

        return result;
    }
}
