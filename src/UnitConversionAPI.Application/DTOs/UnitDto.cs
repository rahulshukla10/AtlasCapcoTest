namespace UnitConversionAPI.Application.DTOs;

/// <summary>Represents a unit as seen by the API consumer.</summary>
public sealed record UnitDto
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Symbol { get; init; } = string.Empty;
    public IReadOnlyList<string> Aliases { get; init; } = [];
}
