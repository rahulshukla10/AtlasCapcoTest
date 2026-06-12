namespace UnitConversionAPI.Application.DTOs;

/// <summary>Represents a conversion category as seen by the API consumer.</summary>
public sealed record CategoryDto
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int UnitCount { get; init; }
}
