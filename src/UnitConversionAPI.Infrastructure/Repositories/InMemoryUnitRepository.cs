using UnitConversionAPI.Domain.Entities;
using UnitConversionAPI.Domain.Interfaces;
using UnitConversionAPI.Infrastructure.Data;

namespace UnitConversionAPI.Infrastructure.Repositories;

/// <summary>
/// In-memory implementation of <see cref="IUnitRepository"/> backed by <see cref="UnitDefinitions"/>.
/// Replace this with a database-backed implementation when persistence is required.
/// </summary>
public sealed class InMemoryUnitRepository : IUnitRepository
{
    private readonly IReadOnlyList<ConversionCategory> _categories = UnitDefinitions.All;

    // Build a flattened lookup: (alias lowercase) -> (Unit, Category) for O(1) access.
    private readonly Dictionary<string, (Unit Unit, ConversionCategory Category)> _unitLookup;

    public InMemoryUnitRepository()
    {
        _unitLookup = new Dictionary<string, (Unit, ConversionCategory)>(StringComparer.OrdinalIgnoreCase);

        foreach (var category in _categories)
        {
            foreach (var unit in category.Units)
            {
                // Register by canonical ID
                _unitLookup.TryAdd(unit.Id.ToLowerInvariant(), (unit, category));

                // Register by each alias
                foreach (var alias in unit.Aliases)
                {
                    _unitLookup.TryAdd(alias.ToLowerInvariant(), (unit, category));
                }
            }
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<ConversionCategory> GetAllCategories() => _categories;

    /// <inheritdoc />
    public ConversionCategory? GetCategoryById(string categoryId) =>
        _categories.FirstOrDefault(c => c.Id.Equals(categoryId, StringComparison.OrdinalIgnoreCase));

    /// <inheritdoc />
    public (Unit? Unit, ConversionCategory? Category) FindUnit(string unitIdOrAlias)
    {
        if (_unitLookup.TryGetValue(unitIdOrAlias.Trim().ToLowerInvariant(), out var result))
            return result;

        return (null, null);
    }

    /// <inheritdoc />
    public IReadOnlyList<Unit> GetAllUnits() =>
        _categories.SelectMany(c => c.Units).ToList();
}
