namespace UnitConversionAPI.Domain.Entities;

/// <summary>
/// Encapsulates the result of a unit conversion operation.
/// </summary>
public sealed class ConversionResult
{
    public double OriginalValue { get; init; }
    public double ConvertedValue { get; init; }
    public Unit FromUnit { get; init; } = null!;
    public Unit ToUnit { get; init; } = null!;
    public ConversionCategory Category { get; init; } = null!;
}
