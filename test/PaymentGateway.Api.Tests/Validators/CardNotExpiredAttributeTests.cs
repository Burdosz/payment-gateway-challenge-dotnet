using System.ComponentModel.DataAnnotations;

using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Validation;

using Xunit;

namespace PaymentGateway.Api.Tests.Validators;

public class CardNotExpiredAttributeTests
{
    private readonly CardNotExpiredAttribute _attribute = new();

    private ValidationContext CreateContext(object instance) => new(instance);

    [Fact]
    public void IsValid_WithFutureDate_ReturnsSuccess()
    {
        var request = new PostPaymentRequest
        {
            ExpiryMonth = DateTime.Now.AddMonths(1).Month,
            ExpiryYear = DateTime.Now.AddMonths(1).Year
        };

        var result = _attribute.GetValidationResult(request, CreateContext(request));

        Assert.Equal(ValidationResult.Success, result);
    }

    [Fact]
    public void IsValid_WithFutureMonthAndCurrentYear_ReturnsSuccess()
    {
        var request = new PostPaymentRequest
        {
            ExpiryMonth = DateTime.Now.AddMonths(1).Month,
            ExpiryYear = DateTime.Now.Year
        };

        var result = _attribute.GetValidationResult(request, CreateContext(request));

        Assert.Equal(ValidationResult.Success, result);
    }

    [Fact]
    public void IsValid_WithPastDate_ReturnsCardExpiredError()
    {
        var request = new PostPaymentRequest
        {
            ExpiryMonth = 1,
            ExpiryYear = 2000
        };

        var result = _attribute.GetValidationResult(request, CreateContext(request));

        Assert.NotEqual(ValidationResult.Success, result);
        Assert.Equal("Card expired", result?.ErrorMessage);
    }
    
    [Fact]
    public void IsValid_WithCurrentMonthAndCurrentYear_ReturnsSuccess()
    {
        var request = new PostPaymentRequest
        {
            ExpiryMonth = DateTime.Now.Month,
            ExpiryYear = DateTime.Now.Year
        };

        var result = _attribute.GetValidationResult(request, CreateContext(request));

        Assert.Equal(ValidationResult.Success, result);
    }
    

    [Fact]
    public void IsValid_WithNullValues_ReturnsInvalidRequestError()
    {
        var request = new PostPaymentRequest
        {
            ExpiryMonth = null,
            ExpiryYear = null
        };

        var result = _attribute.GetValidationResult(request, CreateContext(request));

        Assert.NotEqual(ValidationResult.Success, result);
        Assert.Equal("Payment request is invalid", result?.ErrorMessage);
    }
}