using PaymentGateway.Payments.Models;

namespace PaymentGateway.Payments;

public interface IPaymentClient
{
    Task<PaymentResponse?> Process(PaymentRequest paymentRequest);
}