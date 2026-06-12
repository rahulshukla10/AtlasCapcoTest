# Unit Conversion API

A production-ready **ASP.NET Core Web API** that converts numerical values between different units of measurement. Supports **10 conversion categories** and **89 units** — with an architecture designed to grow to hundreds of units backed by a database with minimal changes.

## Features

- **10 Categories**: Length, Temperature, Weight/Mass, Volume, Speed, Area, Pressure, Data Storage, Energy, Time
- **89 Units** with multiple aliases (e.g., `celsius`, `°C`, `centigrade` all resolve to the same unit)
- **Case-insensitive** unit lookup
- **Interactive Swagger UI** at the application root (`/`)
- **Consistent error responses** (RFC 7807 Problem Details)
- **Fully tested** — 53 tests covering unit conversions, edge cases, and full HTTP integration

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Run Locally

```bash
# Clone the repository
git clone <repository-url>
cd UnitConversionAPI

# Run the API
dotnet run --project src/UnitConversionAPI.API

# The API is now available at:
# http://localhost:5000       — API root (redirects to Swagger UI)
# http://localhost:5000/swagger — Interactive Swagger UI
```

> **Tip**: Swagger UI opens automatically at the root URL in development mode. Use it to explore and try every endpoint interactively.

### Run Tests

```bash
dotnet test
```

Expected output:
```
Passed!  - Failed: 0, Passed: 53, Skipped: 0, Total: 53
```

---

## API Reference

### Convert a Value

**`POST /api/conversions/convert`**

Request:
```json
{
  "value": 100,
  "fromUnit": "celsius",
  "toUnit": "fahrenheit"
}
```

Response:
```json
{
  "originalValue": 100,
  "convertedValue": 212,
  "fromUnit": "celsius",
  "fromUnitName": "Celsius",
  "fromUnitSymbol": "°C",
  "toUnit": "fahrenheit",
  "toUnitName": "Fahrenheit",
  "toUnitSymbol": "°F",
  "category": "temperature",
  "categoryName": "Temperature"
}
```

### Discover Categories

**`GET /api/conversions/categories`** — Lists all 10 categories.

**`GET /api/conversions/categories/{categoryId}/units`** — Lists units in a category (e.g., `/api/conversions/categories/temperature/units`).

**`GET /api/conversions/units`** — Lists all 89 units across all categories.

---

## Supported Categories & Units

| Category | ID | Base Unit | Example Units |
|---|---|---|---|
| Length | `length` | meter | `meter`, `km`, `mile`, `foot`, `inch`, `nautical-mile` |
| Temperature | `temperature` | kelvin | `celsius`, `fahrenheit`, `kelvin`, `rankine` |
| Weight/Mass | `weight` | kilogram | `kg`, `pound`, `gram`, `ounce`, `stone`, `metric-ton` |
| Volume | `volume` | liter | `liter`, `us-gallon`, `cup`, `milliliter`, `pint` |
| Speed | `speed` | m/s | `km/h`, `mph`, `knot`, `mach` |
| Area | `area` | m² | `hectare`, `acre`, `square-foot`, `square-mile` |
| Pressure | `pressure` | pascal | `bar`, `psi`, `atmosphere`, `torr` |
| Data Storage | `data-storage` | byte | `kb`, `MB`, `GB`, `TB`, `bit` |
| Energy | `energy` | joule | `kilocalorie`, `kWh`, `BTU`, `electronvolt` |
| Time | `time` | second | `minute`, `hour`, `day`, `week`, `year` |

Units support multiple aliases. For example, all of the following are valid:
- `celsius`, `centigrade`, `°C`, `c`
- `kg`, `kilogram`, `kilograms`, `kilogramme`
- `km/h`, `kmh`, `kph`, `kilometers per hour`

---

## Project Structure

```
UnitConversionAPI/
├── src/
│   ├── UnitConversionAPI.API/            # Web API — controllers, middleware, DI setup
│   │   ├── Controllers/
│   │   │   └── ConversionsController.cs  # 4 endpoints
│   │   ├── Middleware/
│   │   │   └── ExceptionHandlingMiddleware.cs
│   │   └── Program.cs
│   ├── UnitConversionAPI.Application/    # Business logic — services, DTOs, validators
│   │   ├── DTOs/
│   │   ├── Exceptions/
│   │   ├── Interfaces/
│   │   ├── Services/
│   │   │   └── ConversionService.cs      # Core conversion logic
│   │   └── Validators/
│   ├── UnitConversionAPI.Domain/         # Core domain — entities, interfaces
│   │   ├── Entities/
│   │   │   ├── Unit.cs
│   │   │   ├── ConversionCategory.cs
│   │   │   └── ConversionResult.cs
│   │   └── Interfaces/
│   │       └── IUnitRepository.cs        # Repository contract
│   └── UnitConversionAPI.Infrastructure/ # Data layer — currently in-memory
│       ├── Data/
│       │   └── UnitDefinitions.cs        # All unit definitions live here
│       ├── Repositories/
│       │   └── InMemoryUnitRepository.cs # O(1) alias lookup
│       └── DependencyInjection.cs
└── tests/
    └── UnitConversionAPI.Tests/
        ├── ConversionServiceTests.cs         # 44 unit tests
        └── ConversionControllerIntegrationTests.cs  # 9 integration tests
```

---

## Design Decisions & Trade-offs

### Architecture: Clean Architecture (4-layer)

**Why**: Enforces hard dependency boundaries so the data layer can be swapped (in-memory → EF Core → external service) without touching business logic. Each layer only knows about the layer below it.

**Trade-off**: More ceremony for a small project, but justified by the explicit future requirement of supporting "hundreds of units."

### Two-Step Conversion (via Base Unit)

Each category has one base unit (e.g., Kelvin for temperature, meters for length). Converting A → B always goes: A → base → B.

**Why**: With N units, you need only N conversion definitions instead of N² pair-wise definitions. Adding a new unit requires defining only its factor to/from the base unit.

### Non-linear Temperature Handling

Temperature uses conversion *functions* (`Func<double, double>`) rather than a simple multiplication factor, because °C and °F have non-linear relationships (offsets + scale). The `Unit` entity supports both strategies — linear units use `ToBaseFactor`, non-linear units use `ToBaseUnit`/`FromBaseUnit` functions.

### In-memory Repository

Data is currently hardcoded in `UnitDefinitions.cs`. The `IUnitRepository` interface means a database-backed implementation can be swapped in by changing one DI registration in `DependencyInjection.cs`.

**To add a database**: implement `IUnitRepository` against EF Core and register it instead of `InMemoryUnitRepository`.

### Case-insensitive Alias Resolution

The repository builds a `Dictionary<string, (Unit, Category)>` at startup (O(1) lookups at request time). All aliases are lowercased at build time, and lookups are also lowercased, making the system user-friendly and robust.

### Swagger at Root (`/`)

`RoutePrefix = string.Empty` makes Swagger the landing page at `http://localhost:5000/`. This is intentional for developer experience — the API is immediately explorable without reading documentation.

---

## Adding New Units or Categories

**Add a unit** to an existing category in [`UnitDefinitions.cs`](src/UnitConversionAPI.Infrastructure/Data/UnitDefinitions.cs):
```csharp
new Unit { Id = "furlong", Name = "Furlong", Symbol = "fur",
           Aliases = ["fur", "furlongs"], ToBaseFactor = 201.168 }
```

**Add a new category** — create a new `ConversionCategory` block and add it to the `All` list at the bottom of the same file.

No other files need to change.
