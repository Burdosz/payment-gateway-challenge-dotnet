using System.ComponentModel.DataAnnotations;

using PaymentGateway.Payments.Models;

namespace PaymentGateway.Api.Validation;

public class IsoCurrencyCodeAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string currencyCode)
            return new ValidationResult("Currency code is missing");

        if (IsoCurrencyCodes.IsoCurrencyCodeSet.Contains(currencyCode))
            return ValidationResult.Success;

        return new ValidationResult("Currency code is not supported");
    }
}