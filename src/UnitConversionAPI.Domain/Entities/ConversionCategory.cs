namespace UnitConversionAPI.Domain.Entities;

/// <summary>
/// Represents a category of related units of measurement (e.g., Length, Temperature).
/// </summary>
public sealed class ConversionCategory
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public IReadOnlyList<Unit> Units { get; init; } = [];
}
