namespace UnitConversionAPI.Application.Exceptions;

/// <summary>
/// Thrown when a unit identifier cannot be resolved to a known unit.
/// </summary>
public sealed class UnitNotFoundException : Exception
{
    public string UnitIdentifier { get; }

    public UnitNotFoundException(string unitIdentifier)
        : base($"Unit '{unitIdentifier}' was not found. Use GET /api/conversions/units to see all supported units.")
    {
        UnitIdentifier = unitIdentifier;
    }
}

/// <summary>
/// Thrown when a conversion is attempted between units belonging to different categories
/// (e.g., converting kilograms to meters).
/// </summary>
public sealed class IncompatibleUnitsException : Exception
{
    public string FromUnit { get; }
    public string ToUnit { get; }
    public string FromCategory { get; }
    public string ToCategory { get; }

    public IncompatibleUnitsException(string fromUnit, string toUnit, string fromCategory, string toCategory)
        : base($"Cannot convert '{fromUnit}' ({fromCategory}) to '{toUnit}' ({toCategory}): units belong to different categories.")
    {
        FromUnit = fromUnit;
        ToUnit = toUnit;
        FromCategory = fromCategory;
        ToCategory = toCategory;
    }
}

/// <summary>
/// Thrown when a requested category does not exist.
/// </summary>
public sealed class CategoryNotFoundException : Exception
{
    public string CategoryId { get; }

    public CategoryNotFoundException(string categoryId)
        : base($"Category '{categoryId}' was not found. Use GET /api/conversions/categories to see all supported categories.")
    {
        CategoryId = categoryId;
    }
}
