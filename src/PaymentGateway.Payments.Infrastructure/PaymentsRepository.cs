using PaymentGateway.Payments.Models;

namespace PaymentGateway.Payments.Infrastructure;

public class PaymentsRepository : IPaymentsRepository
{
    private readonly List<PaymentDetails> _payments = new();

    public Task Add(PaymentDetails payment)
    {
        _payments.Add(payment);
        return Task.CompletedTask;
    }

    public Task<PaymentDetails?> Get(Guid id)
    {
        return Task.FromResult(_payments.FirstOrDefault(p => p.Id == id));
    }
}