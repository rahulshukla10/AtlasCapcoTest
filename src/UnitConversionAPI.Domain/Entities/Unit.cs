namespace UnitConversionAPI.Domain.Entities;

/// <summary>
/// Represents a unit of measurement with its conversion factor relative to the category's base unit.
/// For non-linear units (e.g., temperature), <see cref="ToBaseUnit"/> and <see cref="FromBaseUnit"/>
/// functions override the linear factor approach.
/// </summary>
public sealed class Unit
{
    /// <summary>Canonical identifier (e.g., "meter", "celsius").</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>Display name (e.g., "Meter", "Celsius").</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Symbol used in formulas (e.g., "m", "°C").</summary>
    public string Symbol { get; init; } = string.Empty;

    /// <summary>Alternative names/abbreviations (e.g., ["m", "metres", "meter"]).</summary>
    public IReadOnlyList<string> Aliases { get; init; } = [];

    /// <summary>
    /// Multiplication factor to convert this unit to the category's base unit.
    /// Used for linear conversions only; ignored when <see cref="ToBaseUnit"/> is set.
    /// </summary>
    public double? ToBaseFactor { get; init; }

    /// <summary>
    /// Custom function to convert from this unit to the category's base unit.
    /// Required for non-linear units like temperature.
    /// </summary>
    public Func<double, double>? ToBaseUnit { get; init; }

    /// <summary>
    /// Custom function to convert from the category's base unit to this unit.
    /// Required for non-linear units like temperature.
    /// </summary>
    public Func<double, double>? FromBaseUnit { get; init; }
}
