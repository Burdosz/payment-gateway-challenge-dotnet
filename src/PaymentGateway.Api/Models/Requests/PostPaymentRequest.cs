using System.ComponentModel.DataAnnotations;

using PaymentGateway.Api.Validation;

namespace PaymentGateway.Api.Models.Requests;

[CardNotExpired]
public class PostPaymentRequest
{
    [Required]
    [Length(14, 19)]
    [RegularExpression(@"^\d+$")]
    public string CardNumber { get; set; }
    [Required]
    [Range(1, 12)]
    public int? ExpiryMonth { get; set; }
    [Required]
    public int? ExpiryYear { get; set; }
    [Required]
    [IsoCurrencyCode]
    public string Currency { get; set; }
    [Required]
    public int? Amount { get; set; }
    [Required]
    [Length(3, 4)]
    [RegularExpression(@"^\d+$")]
    public string Cvv { get; set; }
}