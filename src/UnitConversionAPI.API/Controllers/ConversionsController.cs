using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using UnitConversionAPI.Application.DTOs;
using UnitConversionAPI.Application.Interfaces;

namespace UnitConversionAPI.API.Controllers;

/// <summary>
/// Provides endpoints to convert values between units of measurement
/// and to discover available categories and units.
/// </summary>
[ApiController]
[Route("api/conversions")]
[Produces("application/json")]
public sealed class ConversionsController : ControllerBase
{
    private readonly IConversionService _conversionService;
    private readonly IValidator<ConversionRequest> _validator;

    public ConversionsController(IConversionService conversionService, IValidator<ConversionRequest> validator)
    {
        _conversionService = conversionService;
        _validator = validator;
    }

    /// <summary>
    /// Converts a numerical value from one unit to another.
    /// </summary>
    /// <param name="request">The conversion parameters.</param>
    /// <returns>The conversion result with full metadata.</returns>
    /// <response code="200">Conversion succeeded.</response>
    /// <response code="400">Invalid request or incompatible units.</response>
    [HttpPost("convert")]
    [ProducesResponseType(typeof(ConversionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult Convert([FromBody] ConversionRequest request)
    {
        var validation = _validator.Validate(request);
        if (!validation.IsValid)
        {
            return BadRequest(new
            {
                type = "https://httpstatuses.io/400",
                title = "Validation Failed",
                status = 400,
                errors = validation.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage }),
            });
        }

        var result = _conversionService.Convert(request);
        return Ok(result);
    }

    /// <summary>
    /// Returns all supported conversion categories.
    /// </summary>
    /// <response code="200">List of categories.</response>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryDto>), StatusCodes.Status200OK)]
    public IActionResult GetCategories()
    {
        var categories = _conversionService.GetCategories();
        return Ok(categories);
    }

    /// <summary>
    /// Returns all units within a specific category.
    /// </summary>
    /// <param name="categoryId">The category identifier (e.g., "length", "temperature").</param>
    /// <response code="200">List of units in the category.</response>
    /// <response code="404">Category not found.</response>
    [HttpGet("categories/{categoryId}/units")]
    [ProducesResponseType(typeof(IReadOnlyList<UnitDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetUnitsForCategory([FromRoute] string categoryId)
    {
        var units = _conversionService.GetUnitsForCategory(categoryId);
        return Ok(units);
    }

    /// <summary>
    /// Returns all supported units across all categories.
    /// </summary>
    /// <response code="200">List of all units.</response>
    [HttpGet("units")]
    [ProducesResponseType(typeof(IReadOnlyList<UnitDto>), StatusCodes.Status200OK)]
    public IActionResult GetAllUnits()
    {
        var units = _conversionService.GetAllUnits();
        return Ok(units);
    }
}
