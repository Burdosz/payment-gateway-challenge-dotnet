using System.ComponentModel.DataAnnotations;

using PaymentGateway.Api.Validation;

using Xunit;

namespace PaymentGateway.Api.Tests.Validators;

public class IsoCurrencyCodeAttributeTests
{
    private static readonly ValidationContext ValidationContext = new(new object());
    private readonly IsoCurrencyCodeAttribute _attribute = new();

    [Theory]
    [InlineData("GBP")]
    [InlineData("USD")]
    [InlineData("EUR")]
    public void IsValid_WithValidCurrencyCode_ReturnsSuccess(string currencyCode)
    {
        var result = _attribute.GetValidationResult(currencyCode, ValidationContext);

        Assert.Equal(ValidationResult.Success, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("JPY")]
    [InlineData("ABC")]
    public void IsValid_WithInvalidCurrencyCode_ReturnsInvalidCurrencyError(string currencyCode)
    {
        var result = _attribute.GetValidationResult(currencyCode, ValidationContext);

        Assert.NotEqual(ValidationResult.Success, result);
        Assert.Equal("Currency code is not supported", result?.ErrorMessage);
    }

    [Fact]
    public void IsValid_WithNullCurrencyCode_ReturnsCurrencyMissingError()
    {
        var result = _attribute.GetValidationResult(null, ValidationContext);

        Assert.NotEqual(ValidationResult.Success, result);
        Assert.Equal("Currency code is missing", result?.ErrorMessage);
    }
}