using UnitConversionAPI.Domain.Entities;

namespace UnitConversionAPI.Infrastructure.Data;

/// <summary>
/// Static definitions for all supported unit categories and units.
/// To add new units: add entries to the appropriate category below, or add a new category.
/// To add new categories: follow the same pattern and add the category to <see cref="All"/>.
/// </summary>
internal static class UnitDefinitions
{
    internal static readonly ConversionCategory Length = new()
    {
        Id = "length",
        Name = "Length",
        Description = "Units of linear distance",
        Units =
        [
            new Unit { Id = "meter", Name = "Meter", Symbol = "m", Aliases = ["m", "meters", "metre", "metres"], ToBaseFactor = 1.0 },
            new Unit { Id = "kilometer", Name = "Kilometer", Symbol = "km", Aliases = ["km", "kilometers", "kilometre", "kilometres"], ToBaseFactor = 1000.0 },
            new Unit { Id = "centimeter", Name = "Centimeter", Symbol = "cm", Aliases = ["cm", "centimeters", "centimetre", "centimetres"], ToBaseFactor = 0.01 },
            new Unit { Id = "millimeter", Name = "Millimeter", Symbol = "mm", Aliases = ["mm", "millimeters", "millimetre", "millimetres"], ToBaseFactor = 0.001 },
            new Unit { Id = "micrometer", Name = "Micrometer", Symbol = "μm", Aliases = ["um", "micrometers", "micrometre", "micrometres", "micron", "microns"], ToBaseFactor = 1e-6 },
            new Unit { Id = "nanometer", Name = "Nanometer", Symbol = "nm", Aliases = ["nm", "nanometers", "nanometre", "nanometres"], ToBaseFactor = 1e-9 },
            new Unit { Id = "mile", Name = "Mile", Symbol = "mi", Aliases = ["mi", "miles"], ToBaseFactor = 1609.344 },
            new Unit { Id = "yard", Name = "Yard", Symbol = "yd", Aliases = ["yd", "yards"], ToBaseFactor = 0.9144 },
            new Unit { Id = "foot", Name = "Foot", Symbol = "ft", Aliases = ["ft", "feet", "foot"], ToBaseFactor = 0.3048 },
            new Unit { Id = "inch", Name = "Inch", Symbol = "in", Aliases = ["in", "inches", "inch"], ToBaseFactor = 0.0254 },
            new Unit { Id = "nautical-mile", Name = "Nautical Mile", Symbol = "nmi", Aliases = ["nmi", "nautical miles", "nautical mile", "nm_nautical"], ToBaseFactor = 1852.0 },
            new Unit { Id = "light-year", Name = "Light-Year", Symbol = "ly", Aliases = ["ly", "light years", "light year"], ToBaseFactor = 9.461e15 },
        ]
    };

    /// <summary>
    /// Temperature uses non-linear conversion functions.
    /// Base unit: Kelvin (K).
    /// </summary>
    internal static readonly ConversionCategory Temperature = new()
    {
        Id = "temperature",
        Name = "Temperature",
        Description = "Units of thermal energy measurement",
        Units =
        [
            new Unit
            {
                Id = "celsius",
                Name = "Celsius",
                Symbol = "°C",
                Aliases = ["c", "celsius", "centigrade"],
                ToBaseUnit = c => c + 273.15,
                FromBaseUnit = k => k - 273.15,
            },
            new Unit
            {
                Id = "kelvin",
                Name = "Kelvin",
                Symbol = "K",
                Aliases = ["k", "kelvin"],
                ToBaseUnit = k => k,
                FromBaseUnit = k => k,
            },
            new Unit
            {
                Id = "fahrenheit",
                Name = "Fahrenheit",
                Symbol = "°F",
                Aliases = ["f", "fahrenheit"],
                ToBaseUnit = f => (f - 32.0) * 5.0 / 9.0 + 273.15,
                FromBaseUnit = k => (k - 273.15) * 9.0 / 5.0 + 32.0,
            },
            new Unit
            {
                Id = "rankine",
                Name = "Rankine",
                Symbol = "°R",
                Aliases = ["r", "rankine", "ra"],
                ToBaseUnit = ra => ra * 5.0 / 9.0,
                FromBaseUnit = k => k * 9.0 / 5.0,
            },
        ]
    };

    /// <summary>Base unit: kilogram (kg).</summary>
    internal static readonly ConversionCategory Weight = new()
    {
        Id = "weight",
        Name = "Weight / Mass",
        Description = "Units of mass and weight",
        Units =
        [
            new Unit { Id = "kilogram", Name = "Kilogram", Symbol = "kg", Aliases = ["kg", "kilograms", "kilogramme"], ToBaseFactor = 1.0 },
            new Unit { Id = "gram", Name = "Gram", Symbol = "g", Aliases = ["g", "grams", "gramme"], ToBaseFactor = 0.001 },
            new Unit { Id = "milligram", Name = "Milligram", Symbol = "mg", Aliases = ["mg", "milligrams"], ToBaseFactor = 1e-6 },
            new Unit { Id = "microgram", Name = "Microgram", Symbol = "μg", Aliases = ["ug", "micrograms"], ToBaseFactor = 1e-9 },
            new Unit { Id = "metric-ton", Name = "Metric Ton", Symbol = "t", Aliases = ["t", "metric ton", "metric tons", "tonne", "tonnes"], ToBaseFactor = 1000.0 },
            new Unit { Id = "pound", Name = "Pound", Symbol = "lb", Aliases = ["lb", "lbs", "pounds", "pound"], ToBaseFactor = 0.45359237 },
            new Unit { Id = "ounce", Name = "Ounce", Symbol = "oz", Aliases = ["oz", "ounces", "ounce"], ToBaseFactor = 0.028349523125 },
            new Unit { Id = "stone", Name = "Stone", Symbol = "st", Aliases = ["st", "stones", "stone"], ToBaseFactor = 6.35029318 },
            new Unit { Id = "short-ton", Name = "Short Ton (US)", Symbol = "ton", Aliases = ["short ton", "short tons", "us ton", "ton"], ToBaseFactor = 907.18474 },
            new Unit { Id = "long-ton", Name = "Long Ton (UK)", Symbol = "long ton", Aliases = ["long ton", "long tons", "uk ton", "imperial ton"], ToBaseFactor = 1016.0469088 },
        ]
    };

    /// <summary>Base unit: liter (L).</summary>
    internal static readonly ConversionCategory Volume = new()
    {
        Id = "volume",
        Name = "Volume",
        Description = "Units of three-dimensional space",
        Units =
        [
            new Unit { Id = "liter", Name = "Liter", Symbol = "L", Aliases = ["l", "L", "liter", "liters", "litre", "litres"], ToBaseFactor = 1.0 },
            new Unit { Id = "milliliter", Name = "Milliliter", Symbol = "mL", Aliases = ["ml", "mL", "milliliter", "milliliters", "millilitre"], ToBaseFactor = 0.001 },
            new Unit { Id = "cubic-meter", Name = "Cubic Meter", Symbol = "m³", Aliases = ["m3", "cubic meter", "cubic meters", "cubic metre"], ToBaseFactor = 1000.0 },
            new Unit { Id = "cubic-centimeter", Name = "Cubic Centimeter", Symbol = "cm³", Aliases = ["cm3", "cubic centimeter", "cc"], ToBaseFactor = 0.001 },
            new Unit { Id = "us-gallon", Name = "US Gallon", Symbol = "gal", Aliases = ["gal", "gallon", "gallons", "us gallon", "us gallons"], ToBaseFactor = 3.785411784 },
            new Unit { Id = "imperial-gallon", Name = "Imperial Gallon", Symbol = "imp gal", Aliases = ["imperial gallon", "uk gallon", "imp gal"], ToBaseFactor = 4.54609 },
            new Unit { Id = "us-pint", Name = "US Pint", Symbol = "pt", Aliases = ["pt", "pint", "pints", "us pint"], ToBaseFactor = 0.473176473 },
            new Unit { Id = "imperial-pint", Name = "Imperial Pint", Symbol = "imp pt", Aliases = ["imperial pint", "uk pint"], ToBaseFactor = 0.56826125 },
            new Unit { Id = "us-fluid-ounce", Name = "US Fluid Ounce", Symbol = "fl oz", Aliases = ["fl oz", "fluid ounce", "fluid ounces", "us fluid ounce"], ToBaseFactor = 0.0295735296 },
            new Unit { Id = "cup", Name = "Cup (US)", Symbol = "cup", Aliases = ["cup", "cups"], ToBaseFactor = 0.2365882365 },
            new Unit { Id = "tablespoon", Name = "Tablespoon (US)", Symbol = "tbsp", Aliases = ["tbsp", "tablespoon", "tablespoons"], ToBaseFactor = 0.014786765 },
            new Unit { Id = "teaspoon", Name = "Teaspoon (US)", Symbol = "tsp", Aliases = ["tsp", "teaspoon", "teaspoons"], ToBaseFactor = 0.00492892159 },
        ]
    };

    /// <summary>Base unit: meters per second (m/s).</summary>
    internal static readonly ConversionCategory Speed = new()
    {
        Id = "speed",
        Name = "Speed",
        Description = "Units of velocity",
        Units =
        [
            new Unit { Id = "meter-per-second", Name = "Meters per Second", Symbol = "m/s", Aliases = ["m/s", "mps", "meters per second", "m s"], ToBaseFactor = 1.0 },
            new Unit { Id = "kilometer-per-hour", Name = "Kilometers per Hour", Symbol = "km/h", Aliases = ["km/h", "kmh", "kph", "kilometers per hour", "kilometres per hour"], ToBaseFactor = 1.0 / 3.6 },
            new Unit { Id = "mile-per-hour", Name = "Miles per Hour", Symbol = "mph", Aliases = ["mph", "miles per hour"], ToBaseFactor = 0.44704 },
            new Unit { Id = "knot", Name = "Knot", Symbol = "kn", Aliases = ["kn", "kt", "knot", "knots"], ToBaseFactor = 0.514444 },
            new Unit { Id = "foot-per-second", Name = "Feet per Second", Symbol = "ft/s", Aliases = ["ft/s", "fps", "feet per second"], ToBaseFactor = 0.3048 },
            new Unit { Id = "mach", Name = "Mach", Symbol = "Ma", Aliases = ["mach", "ma"], ToBaseFactor = 340.29 },
        ]
    };

    /// <summary>Base unit: square meter (m²).</summary>
    internal static readonly ConversionCategory Area = new()
    {
        Id = "area",
        Name = "Area",
        Description = "Units of two-dimensional surface",
        Units =
        [
            new Unit { Id = "square-meter", Name = "Square Meter", Symbol = "m²", Aliases = ["m2", "sq m", "square meter", "square meters", "square metre"], ToBaseFactor = 1.0 },
            new Unit { Id = "square-kilometer", Name = "Square Kilometer", Symbol = "km²", Aliases = ["km2", "sq km", "square kilometer", "square kilometre"], ToBaseFactor = 1e6 },
            new Unit { Id = "square-mile", Name = "Square Mile", Symbol = "mi²", Aliases = ["sq mi", "square mile", "square miles", "mi2"], ToBaseFactor = 2589988.110336 },
            new Unit { Id = "square-yard", Name = "Square Yard", Symbol = "yd²", Aliases = ["sq yd", "square yard", "square yards", "yd2"], ToBaseFactor = 0.83612736 },
            new Unit { Id = "square-foot", Name = "Square Foot", Symbol = "ft²", Aliases = ["sq ft", "square foot", "square feet", "ft2"], ToBaseFactor = 0.09290304 },
            new Unit { Id = "square-inch", Name = "Square Inch", Symbol = "in²", Aliases = ["sq in", "square inch", "square inches", "in2"], ToBaseFactor = 0.00064516 },
            new Unit { Id = "acre", Name = "Acre", Symbol = "ac", Aliases = ["ac", "acre", "acres"], ToBaseFactor = 4046.8564224 },
            new Unit { Id = "hectare", Name = "Hectare", Symbol = "ha", Aliases = ["ha", "hectare", "hectares"], ToBaseFactor = 10000.0 },
        ]
    };

    /// <summary>Base unit: Pascal (Pa).</summary>
    internal static readonly ConversionCategory Pressure = new()
    {
        Id = "pressure",
        Name = "Pressure",
        Description = "Units of force per unit area",
        Units =
        [
            new Unit { Id = "pascal", Name = "Pascal", Symbol = "Pa", Aliases = ["pa", "pascal", "pascals"], ToBaseFactor = 1.0 },
            new Unit { Id = "kilopascal", Name = "Kilopascal", Symbol = "kPa", Aliases = ["kpa", "kilopascal", "kilopascals"], ToBaseFactor = 1000.0 },
            new Unit { Id = "megapascal", Name = "Megapascal", Symbol = "MPa", Aliases = ["mpa", "megapascal", "megapascals"], ToBaseFactor = 1e6 },
            new Unit { Id = "bar", Name = "Bar", Symbol = "bar", Aliases = ["bar", "bars"], ToBaseFactor = 100000.0 },
            new Unit { Id = "millibar", Name = "Millibar", Symbol = "mbar", Aliases = ["mbar", "millibar", "millibars"], ToBaseFactor = 100.0 },
            new Unit { Id = "psi", Name = "Pounds per Square Inch", Symbol = "psi", Aliases = ["psi", "pounds per square inch"], ToBaseFactor = 6894.757293168 },
            new Unit { Id = "atmosphere", Name = "Atmosphere", Symbol = "atm", Aliases = ["atm", "atmosphere", "atmospheres"], ToBaseFactor = 101325.0 },
            new Unit { Id = "torr", Name = "Torr", Symbol = "Torr", Aliases = ["torr", "mmhg", "mm hg", "millimeter of mercury"], ToBaseFactor = 133.322387415 },
        ]
    };

    /// <summary>Base unit: Byte (B).</summary>
    internal static readonly ConversionCategory DataStorage = new()
    {
        Id = "data-storage",
        Name = "Data Storage",
        Description = "Units of digital information",
        Units =
        [
            new Unit { Id = "bit", Name = "Bit", Symbol = "b", Aliases = ["b", "bit", "bits"], ToBaseFactor = 0.125 },
            new Unit { Id = "byte", Name = "Byte", Symbol = "B", Aliases = ["B", "byte", "bytes"], ToBaseFactor = 1.0 },
            new Unit { Id = "kilobyte", Name = "Kilobyte", Symbol = "KB", Aliases = ["kb", "KB", "kilobyte", "kilobytes"], ToBaseFactor = 1024.0 },
            new Unit { Id = "megabyte", Name = "Megabyte", Symbol = "MB", Aliases = ["mb", "MB", "megabyte", "megabytes"], ToBaseFactor = 1048576.0 },
            new Unit { Id = "gigabyte", Name = "Gigabyte", Symbol = "GB", Aliases = ["gb", "GB", "gigabyte", "gigabytes"], ToBaseFactor = 1073741824.0 },
            new Unit { Id = "terabyte", Name = "Terabyte", Symbol = "TB", Aliases = ["tb", "TB", "terabyte", "terabytes"], ToBaseFactor = 1099511627776.0 },
            new Unit { Id = "petabyte", Name = "Petabyte", Symbol = "PB", Aliases = ["pb", "PB", "petabyte", "petabytes"], ToBaseFactor = 1125899906842624.0 },
            new Unit { Id = "kibibyte", Name = "Kibibyte", Symbol = "KiB", Aliases = ["kib", "KiB", "kibibyte", "kibibytes"], ToBaseFactor = 1024.0 },
            new Unit { Id = "mebibyte", Name = "Mebibyte", Symbol = "MiB", Aliases = ["mib", "MiB", "mebibyte", "mebibytes"], ToBaseFactor = 1048576.0 },
            new Unit { Id = "gibibyte", Name = "Gibibyte", Symbol = "GiB", Aliases = ["gib", "GiB", "gibibyte", "gibibytes"], ToBaseFactor = 1073741824.0 },
        ]
    };

    /// <summary>Base unit: Joule (J).</summary>
    internal static readonly ConversionCategory Energy = new()
    {
        Id = "energy",
        Name = "Energy",
        Description = "Units of work and heat",
        Units =
        [
            new Unit { Id = "joule", Name = "Joule", Symbol = "J", Aliases = ["j", "joule", "joules"], ToBaseFactor = 1.0 },
            new Unit { Id = "kilojoule", Name = "Kilojoule", Symbol = "kJ", Aliases = ["kj", "kilojoule", "kilojoules"], ToBaseFactor = 1000.0 },
            new Unit { Id = "megajoule", Name = "Megajoule", Symbol = "MJ", Aliases = ["mj", "megajoule", "megajoules"], ToBaseFactor = 1e6 },
            new Unit { Id = "calorie", Name = "Calorie (small)", Symbol = "cal", Aliases = ["cal", "calorie", "calories"], ToBaseFactor = 4.184 },
            new Unit { Id = "kilocalorie", Name = "Kilocalorie (food Calorie)", Symbol = "kcal", Aliases = ["kcal", "kilocalorie", "kilocalories", "Cal", "food calorie"], ToBaseFactor = 4184.0 },
            new Unit { Id = "kilowatt-hour", Name = "Kilowatt-Hour", Symbol = "kWh", Aliases = ["kwh", "kWh", "kilowatt hour", "kilowatt-hour"], ToBaseFactor = 3600000.0 },
            new Unit { Id = "watt-hour", Name = "Watt-Hour", Symbol = "Wh", Aliases = ["wh", "Wh", "watt hour"], ToBaseFactor = 3600.0 },
            new Unit { Id = "btu", Name = "British Thermal Unit", Symbol = "BTU", Aliases = ["btu", "BTU", "british thermal unit"], ToBaseFactor = 1055.05585262 },
            new Unit { Id = "electronvolt", Name = "Electronvolt", Symbol = "eV", Aliases = ["ev", "eV", "electronvolt", "electron volt"], ToBaseFactor = 1.602176634e-19 },
        ]
    };

    /// <summary>Base unit: Second (s).</summary>
    internal static readonly ConversionCategory Time = new()
    {
        Id = "time",
        Name = "Time",
        Description = "Units of temporal duration",
        Units =
        [
            new Unit { Id = "second", Name = "Second", Symbol = "s", Aliases = ["s", "sec", "second", "seconds"], ToBaseFactor = 1.0 },
            new Unit { Id = "millisecond", Name = "Millisecond", Symbol = "ms", Aliases = ["ms", "millisecond", "milliseconds"], ToBaseFactor = 0.001 },
            new Unit { Id = "microsecond", Name = "Microsecond", Symbol = "μs", Aliases = ["us", "μs", "microsecond", "microseconds"], ToBaseFactor = 1e-6 },
            new Unit { Id = "nanosecond", Name = "Nanosecond", Symbol = "ns", Aliases = ["ns", "nanosecond", "nanoseconds"], ToBaseFactor = 1e-9 },
            new Unit { Id = "minute", Name = "Minute", Symbol = "min", Aliases = ["min", "minute", "minutes"], ToBaseFactor = 60.0 },
            new Unit { Id = "hour", Name = "Hour", Symbol = "h", Aliases = ["h", "hr", "hour", "hours"], ToBaseFactor = 3600.0 },
            new Unit { Id = "day", Name = "Day", Symbol = "d", Aliases = ["d", "day", "days"], ToBaseFactor = 86400.0 },
            new Unit { Id = "week", Name = "Week", Symbol = "wk", Aliases = ["wk", "week", "weeks"], ToBaseFactor = 604800.0 },
            new Unit { Id = "month", Name = "Month (avg)", Symbol = "mo", Aliases = ["mo", "month", "months"], ToBaseFactor = 2629800.0 },
            new Unit { Id = "year", Name = "Year (avg)", Symbol = "yr", Aliases = ["yr", "year", "years"], ToBaseFactor = 31557600.0 },
        ]
    };

    /// <summary>
    /// All categories in order. Add new categories here to register them.
    /// </summary>
    internal static readonly IReadOnlyList<ConversionCategory> All =
    [
        Length,
        Temperature,
        Weight,
        Volume,
        Speed,
        Area,
        Pressure,
        DataStorage,
        Energy,
        Time,
    ];
}
