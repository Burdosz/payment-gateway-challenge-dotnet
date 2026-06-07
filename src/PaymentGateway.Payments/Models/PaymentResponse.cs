using System.Text.Json.Serialization;

namespace PaymentGateway.Payments.Models;

public class PaymentResponse
{
    [JsonPropertyName("authorized")]
    public bool Authorized { get; set; }
    [JsonPropertyName("authorized_code")]
    public string AuthorizationCode { get; set; }
}