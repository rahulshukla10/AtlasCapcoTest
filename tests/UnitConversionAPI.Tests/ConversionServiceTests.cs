using FluentAssertions;
using UnitConversionAPI.Application.DTOs;
using UnitConversionAPI.Application.Exceptions;
using UnitConversionAPI.Application.Services;
using UnitConversionAPI.Infrastructure.Repositories;

namespace UnitConversionAPI.Tests;

/// <summary>
/// Tests for <see cref="ConversionService"/> covering all 10 categories
/// and edge cases (same unit, incompatible units, unknown units).
/// </summary>
public sealed class ConversionServiceTests
{
    private readonly ConversionService _sut;

    public ConversionServiceTests()
    {
        var repo = new InMemoryUnitRepository();
        _sut = new ConversionService(repo);
    }

    // -------------------------------------------------------------------------
    // Temperature (non-linear)
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(0,    "celsius",    "fahrenheit", 32.0)]
    [InlineData(100,  "celsius",    "fahrenheit", 212.0)]
    [InlineData(-40,  "celsius",    "fahrenheit", -40.0)]
    [InlineData(0,    "celsius",    "kelvin",     273.15)]
    [InlineData(100,  "celsius",    "kelvin",     373.15)]
    [InlineData(32,   "fahrenheit", "celsius",    0.0)]
    [InlineData(212,  "fahrenheit", "celsius",    100.0)]
    [InlineData(0,    "kelvin",     "celsius",    -273.15)]
    [InlineData(373.15, "kelvin",   "celsius",    100.0)]
    public void Convert_Temperature_ReturnsCorrectResult(double input, string from, string to, double expected)
    {
        var request = new ConversionRequest { Value = input, FromUnit = from, ToUnit = to };

        var result = _sut.Convert(request);

        result.ConvertedValue.Should().BeApproximately(expected, precision: 0.0001);
        result.Category.Should().Be("temperature");
    }

    // -------------------------------------------------------------------------
    // Length (linear)
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(1,    "kilometer", "meter",  1000.0)]
    [InlineData(1,    "mile",      "meter",  1609.344)]
    [InlineData(1,    "foot",      "meter",  0.3048)]
    [InlineData(1,    "inch",      "cm",     2.54)]
    [InlineData(1,    "meter",     "foot",   3.28084)]
    [InlineData(1,    "meter",     "inch",   39.3701)]
    public void Convert_Length_ReturnsCorrectResult(double input, string from, string to, double expected)
    {
        var result = _sut.Convert(new ConversionRequest { Value = input, FromUnit = from, ToUnit = to });

        result.ConvertedValue.Should().BeApproximately(expected, precision: 0.0001);
        result.Category.Should().Be("length");
    }

    // -------------------------------------------------------------------------
    // Weight / Mass
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(1,    "kilogram", "pound",  2.20462)]
    [InlineData(1,    "pound",    "kg",     0.453592)]
    [InlineData(1000, "gram",     "kg",     1.0)]
    [InlineData(1,    "metric-ton", "kg",   1000.0)]
    [InlineData(1,    "stone",    "kg",     6.35029)]
    public void Convert_Weight_ReturnsCorrectResult(double input, string from, string to, double expected)
    {
        var result = _sut.Convert(new ConversionRequest { Value = input, FromUnit = from, ToUnit = to });

        result.ConvertedValue.Should().BeApproximately(expected, precision: 0.0001);
        result.Category.Should().Be("weight");
    }

    // -------------------------------------------------------------------------
    // Volume
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(1, "liter",     "milliliter", 1000.0)]
    [InlineData(1, "us-gallon", "liter",      3.78541)]
    [InlineData(1, "cup",       "milliliter", 236.588)]
    public void Convert_Volume_ReturnsCorrectResult(double input, string from, string to, double expected)
    {
        var result = _sut.Convert(new ConversionRequest { Value = input, FromUnit = from, ToUnit = to });

        result.ConvertedValue.Should().BeApproximately(expected, precision: 0.001);
        result.Category.Should().Be("volume");
    }

    // -------------------------------------------------------------------------
    // Speed
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(1,   "kilometer-per-hour", "meter-per-second", 0.27778)]
    [InlineData(60,  "mile-per-hour",       "km/h",            96.5606)]
    [InlineData(1,   "knot",               "m/s",             0.51444)]
    public void Convert_Speed_ReturnsCorrectResult(double input, string from, string to, double expected)
    {
        var result = _sut.Convert(new ConversionRequest { Value = input, FromUnit = from, ToUnit = to });

        result.ConvertedValue.Should().BeApproximately(expected, precision: 0.0001);
    }

    // -------------------------------------------------------------------------
    // Energy
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(1,    "kilocalorie", "joule",     4184.0)]
    [InlineData(1,    "kilowatt-hour", "joule",   3600000.0)]
    [InlineData(3600, "joule",       "watt-hour", 1.0)]
    public void Convert_Energy_ReturnsCorrectResult(double input, string from, string to, double expected)
    {
        var result = _sut.Convert(new ConversionRequest { Value = input, FromUnit = from, ToUnit = to });

        result.ConvertedValue.Should().BeApproximately(expected, precision: 0.01);
    }

    // -------------------------------------------------------------------------
    // Data Storage
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(1,    "gigabyte", "megabyte",  1024.0)]
    [InlineData(1024, "kilobyte", "megabyte",  1.0)]
    [InlineData(8,    "bit",      "byte",      1.0)]
    public void Convert_DataStorage_ReturnsCorrectResult(double input, string from, string to, double expected)
    {
        var result = _sut.Convert(new ConversionRequest { Value = input, FromUnit = from, ToUnit = to });

        result.ConvertedValue.Should().BeApproximately(expected, precision: 0.0001);
    }

    // -------------------------------------------------------------------------
    // Same unit -> value unchanged
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(42.5, "meter",   "meter")]
    [InlineData(0,    "celsius", "celsius")]
    [InlineData(100,  "kg",      "kilogram")]
    public void Convert_SameUnit_ReturnsOriginalValue(double input, string from, string to)
    {
        var result = _sut.Convert(new ConversionRequest { Value = input, FromUnit = from, ToUnit = to });

        result.ConvertedValue.Should().BeApproximately(input, precision: 0.0001);
    }

    // -------------------------------------------------------------------------
    // Alias support
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData("centigrade", "fahrenheit")]
    [InlineData("celsius",    "fahrenheit")]
    public void Convert_TemperatureAliases_AreRecognized(string from, string to)
    {
        var result = _sut.Convert(new ConversionRequest { Value = 0, FromUnit = from, ToUnit = to });

        result.ConvertedValue.Should().BeApproximately(32.0, precision: 0.0001);
    }

    // -------------------------------------------------------------------------
    // Error cases
    // -------------------------------------------------------------------------

    [Fact]
    public void Convert_UnknownFromUnit_ThrowsUnitNotFoundException()
    {
        var action = () => _sut.Convert(new ConversionRequest { Value = 1, FromUnit = "zorblax", ToUnit = "meter" });

        action.Should().Throw<UnitNotFoundException>()
            .Which.UnitIdentifier.Should().Be("zorblax");
    }

    [Fact]
    public void Convert_UnknownToUnit_ThrowsUnitNotFoundException()
    {
        var action = () => _sut.Convert(new ConversionRequest { Value = 1, FromUnit = "meter", ToUnit = "quasar" });

        action.Should().Throw<UnitNotFoundException>();
    }

    [Fact]
    public void Convert_IncompatibleCategories_ThrowsIncompatibleUnitsException()
    {
        var action = () => _sut.Convert(new ConversionRequest { Value = 1, FromUnit = "meter", ToUnit = "kilogram" });

        action.Should().Throw<IncompatibleUnitsException>();
    }

    // -------------------------------------------------------------------------
    // Discovery endpoints
    // -------------------------------------------------------------------------

    [Fact]
    public void GetCategories_ReturnsAllTenCategories()
    {
        var categories = _sut.GetCategories();

        categories.Should().HaveCount(10);
        categories.Select(c => c.Id).Should().Contain(
            new[] { "length", "temperature", "weight", "volume", "speed", "area", "pressure", "data-storage", "energy", "time" });
    }

    [Fact]
    public void GetUnitsForCategory_Temperature_ReturnsFourUnits()
    {
        var units = _sut.GetUnitsForCategory("temperature");

        units.Should().HaveCount(4);
        units.Select(u => u.Id).Should().Contain(new[] { "celsius", "fahrenheit", "kelvin", "rankine" });
    }

    [Fact]
    public void GetUnitsForCategory_InvalidCategory_ThrowsCategoryNotFoundException()
    {
        var action = () => _sut.GetUnitsForCategory("invalid-category");

        action.Should().Throw<CategoryNotFoundException>();
    }

    [Fact]
    public void GetAllUnits_ReturnsAtLeast89Units()
    {
        var units = _sut.GetAllUnits();

        units.Count.Should().BeGreaterThanOrEqualTo(89);
    }
}
