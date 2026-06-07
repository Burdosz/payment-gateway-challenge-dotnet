using PaymentGateway.Payments.Models;

namespace PaymentGateway.Payments;

public interface IPaymentsRepository
{
    Task<PaymentDetails?> Get(Guid id);
    Task Add(PaymentDetails payment);

}

public interface IPaymentsProcessor
{
    Task<PaymentDetails?> Process(PaymentRequest paymentRequest);
}