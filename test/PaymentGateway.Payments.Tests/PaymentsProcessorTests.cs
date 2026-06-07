using Moq;

using PaymentGateway.Payments.Models;

using Xunit;

namespace PaymentGateway.Payments.Tests;

public class PaymentsProcessorTests
{
    private readonly Mock<IPaymentClient> _paymentClientMock = new();
    private readonly Mock<IPaymentsRepository> _paymentsRepositoryMock = new();

    private readonly PaymentsProcessor _processor;

    public PaymentsProcessorTests()
    {
        _processor = new PaymentsProcessor(_paymentClientMock.Object, _paymentsRepositoryMock.Object);
    }

    [Fact]
    public async Task Process_WhenPaymentResponseIsNull_ReturnsNull()
    {
        var request = new PaymentRequest();
        _paymentClientMock
            .Setup(c => c.Process(It.IsAny<PaymentRequest>()))
            .ReturnsAsync((PaymentResponse?)null);

        var result = await _processor.Process(request);

        Assert.Null(result);
        _paymentsRepositoryMock.Verify(r => r.Add(It.IsAny<PaymentDetails>()), Times.Never);
    }

    [Theory]
    [InlineData(true, PaymentStatus.Authorized)]
    [InlineData(false, PaymentStatus.Declined)]
    public async Task Process_WhenSuccessfulResponseFromBank_ReturnsDetailsAndAddsToRepository(bool authorisationResponse, PaymentStatus expectedStatus)
    {
        var request = new PaymentRequest
        {
            CardNumber = "1234567812345678",
            Currency = "USD",
            ExpiryMonth = 12,
            ExpiryYear = 2030,
            Amount = 100
        };

        _paymentClientMock
            .Setup(c => c.Process(request))
            .ReturnsAsync(new PaymentResponse { Authorized = authorisationResponse });

        PaymentDetails? savedDetails = null;
        _paymentsRepositoryMock
            .Setup(r => r.Add(It.IsAny<PaymentDetails>()))
            .Callback<PaymentDetails>(p => savedDetails = p);

        var result = await _processor.Process(request);

        Assert.NotNull(result);
        Assert.Equal(expectedStatus, result.Status);
        Assert.Equal(request.CardNumber[^4..], result.CardNumberLastFour);
        Assert.Equal(request.Currency, result.Currency);
        Assert.Equal(request.ExpiryMonth, result.ExpiryMonth);
        Assert.Equal(request.ExpiryYear, result.ExpiryYear);
        Assert.Equal(request.Amount, result.Amount);
        Assert.NotEqual(Guid.Empty, result.Id);

        _paymentsRepositoryMock.Verify(r => r.Add(It.IsAny<PaymentDetails>()), Times.Once);
        Assert.Equal(result, savedDetails);
    }
}