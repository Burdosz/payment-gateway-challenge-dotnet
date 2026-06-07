using System.ComponentModel.DataAnnotations;

using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Validation;

public class CardNotExpiredAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        var paymentRequest = value as PostPaymentRequest;
        if (paymentRequest?.ExpiryMonth is null
           || paymentRequest.ExpiryYear is null)
            return new ValidationResult("Payment request is invalid");

        var lastDaysInMonth = DateTime.DaysInMonth(paymentRequest.ExpiryYear.Value, paymentRequest.ExpiryMonth.Value);
        var dateTime = new DateTimeOffset(
            paymentRequest.ExpiryYear.Value, 
            paymentRequest.ExpiryMonth.Value, 
            lastDaysInMonth,
            23, 59,59, TimeSpan.Zero
            );

        if (dateTime <= DateTime.UtcNow)
            return new ValidationResult("Card expired");

        return ValidationResult.Success;
    }
}