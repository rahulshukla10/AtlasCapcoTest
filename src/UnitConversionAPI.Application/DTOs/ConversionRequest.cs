namespace UnitConversionAPI.Application.DTOs;

/// <summary>Request body for a unit conversion.</summary>
public sealed record ConversionRequest
{
    /// <summary>The numerical value to convert.</summary>
    /// <example>100</example>
    public double Value { get; init; }

    /// <summary>The source unit (ID, symbol, or alias).</summary>
    /// <example>celsius</example>
    public string FromUnit { get; init; } = string.Empty;

    /// <summary>The target unit (ID, symbol, or alias).</summary>
    /// <example>fahrenheit</example>
    public string ToUnit { get; init; } = string.Empty;
}
