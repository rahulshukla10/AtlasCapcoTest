using FluentValidation;
using Microsoft.OpenApi.Models;
using UnitConversionAPI.API.Middleware;
using UnitConversionAPI.Application.DTOs;
using UnitConversionAPI.Application.Validators;
using UnitConversionAPI.Infrastructure;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Services
// ---------------------------------------------------------------------------

builder.Services.AddControllers();

// Register application and infrastructure layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

// FluentValidation
builder.Services.AddScoped<IValidator<ConversionRequest>, ConversionRequestValidator>();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "Unit Conversion API",
        Version     = "v1",
        Description = "A RESTful API for converting numerical values between different units of measurement. " +
                      "Supports 10 categories: Length, Temperature, Weight/Mass, Volume, Speed, Area, Pressure, " +
                      "Data Storage, Energy, and Time — with 90+ units total.",
        Contact = new OpenApiContact
        {
            Name  = "Unit Conversion API",
            Email = "api@example.com",
        },
    });

    // Include XML documentation in Swagger
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// CORS — permissive for local development
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// ---------------------------------------------------------------------------
// Build
// ---------------------------------------------------------------------------

var app = builder.Build();

// ---------------------------------------------------------------------------
// Middleware pipeline
// ---------------------------------------------------------------------------

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Unit Conversion API v1");
        options.RoutePrefix = string.Empty; // Swagger at root "/"
        options.DocumentTitle = "Unit Conversion API";
    });
}

app.UseHttpsRedirection();
app.UseCors();
app.MapControllers();

app.Run();

// Required for integration test WebApplicationFactory
public partial class Program { }
