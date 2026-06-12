using UnitConversionAPI.Domain.Entities;

namespace UnitConversionAPI.Domain.Interfaces;

/// <summary>
/// Contract for accessing unit and category data.
/// Implementations can be backed by in-memory data, a relational database, etc.
/// </summary>
public interface IUnitRepository
{
    /// <summary>Returns all supported conversion categories.</summary>
    IReadOnlyList<ConversionCategory> GetAllCategories();

    /// <summary>Returns a category by its identifier (case-insensitive).</summary>
    ConversionCategory? GetCategoryById(string categoryId);

    /// <summary>
    /// Finds a unit by its ID or any of its aliases (case-insensitive).
    /// Also returns the category it belongs to.
    /// </summary>
    (Unit? Unit, ConversionCategory? Category) FindUnit(string unitIdOrAlias);

    /// <summary>Returns all units across all categories.</summary>
    IReadOnlyList<Unit> GetAllUnits();
}
