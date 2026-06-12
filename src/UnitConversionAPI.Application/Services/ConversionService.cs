using UnitConversionAPI.Application.DTOs;
using UnitConversionAPI.Application.Exceptions;
using UnitConversionAPI.Application.Interfaces;
using UnitConversionAPI.Domain.Entities;
using UnitConversionAPI.Domain.Interfaces;

namespace UnitConversionAPI.Application.Services;

/// <summary>
/// Core service that performs unit conversions using a two-step process:
/// 1. Convert the source value to the category's base unit.
/// 2. Convert the base-unit value to the target unit.
/// This allows any pair of units within the same category to be converted
/// without needing an explicit conversion factor for every pair.
/// </summary>
public sealed class ConversionService : IConversionService
{
    private readonly IUnitRepository _unitRepository;

    public ConversionService(IUnitRepository unitRepository)
    {
        _unitRepository = unitRepository;
    }

    /// <inheritdoc />
    public ConversionResponse Convert(ConversionRequest request)
    {
        // Resolve units — throws if not found
        var (fromUnit, fromCategory) = ResolveUnit(request.FromUnit);
        var (toUnit, toCategory) = ResolveUnit(request.ToUnit);

        // Validate same category
        if (!fromCategory.Id.Equals(toCategory.Id, StringComparison.OrdinalIgnoreCase))
        {
            throw new IncompatibleUnitsException(
                fromUnit.Id, toUnit.Id, fromCategory.Name, toCategory.Name);
        }

        double convertedValue = ConvertValue(request.Value, fromUnit, toUnit);

        return new ConversionResponse
        {
            OriginalValue = request.Value,
            ConvertedValue = Math.Round(convertedValue, 10),
            FromUnit = fromUnit.Id,
            FromUnitName = fromUnit.Name,
            FromUnitSymbol = fromUnit.Symbol,
            ToUnit = toUnit.Id,
            ToUnitName = toUnit.Name,
            ToUnitSymbol = toUnit.Symbol,
            Category = fromCategory.Id,
            CategoryName = fromCategory.Name,
        };
    }

    /// <inheritdoc />
    public IReadOnlyList<CategoryDto> GetCategories() =>
        _unitRepository.GetAllCategories()
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                UnitCount = c.Units.Count,
            })
            .ToList();

    /// <inheritdoc />
    public IReadOnlyList<UnitDto> GetUnitsForCategory(string categoryId)
    {
        var category = _unitRepository.GetCategoryById(categoryId)
            ?? throw new CategoryNotFoundException(categoryId);

        return category.Units.Select(MapToDto).ToList();
    }

    /// <inheritdoc />
    public IReadOnlyList<UnitDto> GetAllUnits() =>
        _unitRepository.GetAllUnits().Select(MapToDto).ToList();

    // -------------------------------------------------------------------------
    // Private helpers
    // -------------------------------------------------------------------------

    private (Unit Unit, ConversionCategory Category) ResolveUnit(string identifier)
    {
        var (unit, category) = _unitRepository.FindUnit(identifier);
        if (unit is null || category is null)
            throw new UnitNotFoundException(identifier);

        return (unit, category);
    }

    /// <summary>
    /// Two-step conversion: source → base unit → target unit.
    /// Supports both linear (factor-based) and non-linear (function-based) conversions.
    /// </summary>
    private static double ConvertValue(double value, Unit from, Unit to)
    {
        // Step 1: to base unit
        double baseValue = from.ToBaseUnit is not null
            ? from.ToBaseUnit(value)
            : value * from.ToBaseFactor!.Value;

        // Step 2: from base unit to target
        double result = to.FromBaseUnit is not null
            ? to.FromBaseUnit(baseValue)
            : baseValue / to.ToBaseFactor!.Value;

        return result;
    }

    private static UnitDto MapToDto(Unit unit) => new()
    {
        Id = unit.Id,
        Name = unit.Name,
        Symbol = unit.Symbol,
        Aliases = unit.Aliases,
    };
}
