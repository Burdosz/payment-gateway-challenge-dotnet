using System.Text.Json.Serialization;

namespace PaymentGateway.Payments.Models;

public class PaymentRequest
{
    public string CardNumber { get; set; }
    public string Cvv { get; set; }
    public int ExpiryMonth { get; set; }
    public int ExpiryYear { get; set; }
    public string Currency { get; set; }
    public int Amount { get; set; }
}