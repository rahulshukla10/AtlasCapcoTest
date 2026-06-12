using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using UnitConversionAPI.Application.DTOs;

namespace UnitConversionAPI.Tests;

/// <summary>
/// Integration tests that exercise the full HTTP pipeline using <see cref="WebApplicationFactory{TEntryPoint}"/>.
/// </summary>
public sealed class ConversionControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ConversionControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostConvert_ValidTemperatureRequest_Returns200WithCorrectResult()
    {
        var request = new ConversionRequest { Value = 100, FromUnit = "celsius", ToUnit = "fahrenheit" };

        var response = await _client.PostAsJsonAsync("/api/conversions/convert", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ConversionResponse>();
        result.Should().NotBeNull();
        result!.ConvertedValue.Should().BeApproximately(212.0, 0.001);
        result.Category.Should().Be("temperature");
        result.FromUnitSymbol.Should().Be("°C");
        result.ToUnitSymbol.Should().Be("°F");
    }

    [Fact]
    public async Task PostConvert_ValidLengthRequest_Returns200WithCorrectResult()
    {
        var request = new ConversionRequest { Value = 1, FromUnit = "mile", ToUnit = "kilometer" };

        var response = await _client.PostAsJsonAsync("/api/conversions/convert", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ConversionResponse>();
        result!.ConvertedValue.Should().BeApproximately(1.60934, 0.0001);
    }

    [Fact]
    public async Task PostConvert_UnknownUnit_Returns400WithProblemDetails()
    {
        var request = new ConversionRequest { Value = 1, FromUnit = "unknownUnit", ToUnit = "meter" };

        var response = await _client.PostAsJsonAsync("/api/conversions/convert", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("unknownUnit");
    }

    [Fact]
    public async Task PostConvert_IncompatibleUnits_Returns400()
    {
        var request = new ConversionRequest { Value = 1, FromUnit = "meter", ToUnit = "kilogram" };

        var response = await _client.PostAsJsonAsync("/api/conversions/convert", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostConvert_EmptyFromUnit_Returns400WithValidationError()
    {
        var request = new ConversionRequest { Value = 1, FromUnit = "", ToUnit = "meter" };

        var response = await _client.PostAsJsonAsync("/api/conversions/convert", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("fromUnit");
    }

    [Fact]
    public async Task GetCategories_Returns200WithTenCategories()
    {
        var response = await _client.GetAsync("/api/conversions/categories");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var categories = await response.Content.ReadFromJsonAsync<List<CategoryDto>>();
        categories.Should().HaveCount(10);
    }

    [Fact]
    public async Task GetUnitsForCategory_Temperature_Returns200WithFourUnits()
    {
        var response = await _client.GetAsync("/api/conversions/categories/temperature/units");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var units = await response.Content.ReadFromJsonAsync<List<UnitDto>>();
        units.Should().HaveCount(4);
    }

    [Fact]
    public async Task GetUnitsForCategory_InvalidCategory_Returns404()
    {
        var response = await _client.GetAsync("/api/conversions/categories/nonexistent/units");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetAllUnits_Returns200WithManyUnits()
    {
        var response = await _client.GetAsync("/api/conversions/units");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var units = await response.Content.ReadFromJsonAsync<List<UnitDto>>();
        units.Should().HaveCountGreaterThanOrEqualTo(89);
    }
}
