using FluentValidation;
using UnitConversionAPI.Application.DTOs;

namespace UnitConversionAPI.Application.Validators;

/// <summary>
/// Validates a <see cref="ConversionRequest"/> before it reaches the service layer.
/// </summary>
public sealed class ConversionRequestValidator : AbstractValidator<ConversionRequest>
{
    public ConversionRequestValidator()
    {
        RuleFor(x => x.FromUnit)
            .NotEmpty()
            .WithMessage("'fromUnit' is required.");

        RuleFor(x => x.ToUnit)
            .NotEmpty()
            .WithMessage("'toUnit' is required.");

        RuleFor(x => x.Value)
            .Must(v => !double.IsNaN(v) && !double.IsInfinity(v))
            .WithMessage("'value' must be a finite number.");
    }
}
