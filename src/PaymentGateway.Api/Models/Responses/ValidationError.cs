using PaymentGateway.Payments.Models;

namespace PaymentGateway.Api.Models.Responses;

public record ValidationError(PaymentStatus Status, Dictionary<string, string[]> Errors);