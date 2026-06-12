using UnitConversionAPI.Application.DTOs;
using UnitConversionAPI.Application.Interfaces;

namespace UnitConversionAPI.Application.Interfaces;

/// <summary>
/// Contract for unit conversion operations.
/// </summary>
public interface IConversionService
{
    /// <summary>Converts a value from one unit to another.</summary>
    ConversionResponse Convert(ConversionRequest request);

    /// <summary>Returns all supported categories.</summary>
    IReadOnlyList<CategoryDto> GetCategories();

    /// <summary>Returns all units in a specific category.</summary>
    IReadOnlyList<UnitDto> GetUnitsForCategory(string categoryId);

    /// <summary>Returns all units across all categories.</summary>
    IReadOnlyList<UnitDto> GetAllUnits();
}
