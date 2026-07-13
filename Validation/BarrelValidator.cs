using BarrelMonkey.Api.Models;

namespace BarrelMonkey.Api.Validation;

public static class BarrelValidator
{
    public static ValidationResult Validate(CreateBarrelRequest request)
    {
        return Validate(request.Name, request.Material, request.Capacity);
    }

    public static ValidationResult Validate(UpdateBarrelRequest request)
    {
        return Validate(request.Name, request.Material, request.Capacity);
    }

    private static ValidationResult Validate(string name, string material, int capacity)
    {
        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(name))
        {
            result.AddError("Name is required.");
        }
        else if (name.Length > 100)
        {
            result.AddError("Name cannot be longer than 100 characters.");
        }

        if (string.IsNullOrWhiteSpace(material))
        {
            result.AddError("Material is required.");
        }
        else if (material.Length > 80)
        {
            result.AddError("Material cannot be longer than 80 characters.");
        }

        if (capacity <= 0)
        {
            result.AddError("Capacity must be greater than zero.");
        }
        else if (capacity > 500)
        {
            result.AddError("Capacity cannot be greater than 500.");
        }

        return result;
    }
}
