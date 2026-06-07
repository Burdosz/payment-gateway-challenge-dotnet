using PaymentGateway.Payments.Models;

namespace PaymentGateway.Payments;

public class PaymentsProcessor : IPaymentsProcessor
{
    private const int NumberOfDigits = 4;
    private readonly IPaymentClient _paymentClient;
    private readonly IPaymentsRepository _paymentsRepository;

    public PaymentsProcessor(IPaymentClient paymentClient, IPaymentsRepository paymentsRepository)
    {
        _paymentClient = paymentClient;
        _paymentsRepository = paymentsRepository;
    }

    public async Task<PaymentDetails?> Process(PaymentRequest paymentRequest)
    {
        var paymentResponse = await _paymentClient.Process(paymentRequest);
        if (paymentResponse == null)
            return null;

        var paymentDetails = new PaymentDetails
        {
            Id = Guid.NewGuid(),
            Status = paymentResponse.Authorized ? PaymentStatus.Authorized : PaymentStatus.Declined,
            CardNumberLastFour = paymentRequest.CardNumber[^NumberOfDigits..],
            Currency = paymentRequest.Currency,
            ExpiryMonth = paymentRequest.ExpiryMonth,
            ExpiryYear = paymentRequest.ExpiryYear,
            Amount = paymentRequest.Amount,
        };

        _paymentsRepository.Add(paymentDetails);

        return paymentDetails;
    }
}