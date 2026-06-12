namespace UnitConversionAPI.Application.DTOs;

/// <summary>Response returned by a successful unit conversion.</summary>
public sealed record ConversionResponse
{
    /// <summary>The original input value.</summary>
    public double OriginalValue { get; init; }

    /// <summary>The converted value (rounded to 10 significant figures).</summary>
    public double ConvertedValue { get; init; }

    /// <summary>The source unit identifier.</summary>
    public string FromUnit { get; init; } = string.Empty;

    /// <summary>The source unit display name.</summary>
    public string FromUnitName { get; init; } = string.Empty;

    /// <summary>The source unit symbol.</summary>
    public string FromUnitSymbol { get; init; } = string.Empty;

    /// <summary>The target unit identifier.</summary>
    public string ToUnit { get; init; } = string.Empty;

    /// <summary>The target unit display name.</summary>
    public string ToUnitName { get; init; } = string.Empty;

    /// <summary>The target unit symbol.</summary>
    public string ToUnitSymbol { get; init; } = string.Empty;

    /// <summary>The category that both units belong to (e.g., "temperature").</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Human-readable name of the category.</summary>
    public string CategoryName { get; init; } = string.Empty;
}
