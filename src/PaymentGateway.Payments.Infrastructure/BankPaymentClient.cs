using System.Net.Http.Json;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PaymentGateway.Payments.Infrastructure.Config;
using PaymentGateway.Payments.Infrastructure.Models;

using Domain = PaymentGateway.Payments.Models;

namespace PaymentGateway.Payments.Infrastructure;

public class BankPaymentClient : IPaymentClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BankPaymentClient> _logger;

    public BankPaymentClient(HttpClient httpClient, IOptions<PaymentClientConfig> options, ILogger<BankPaymentClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _httpClient.BaseAddress = options.Value.BaseUri;
    }

    public async Task<Domain.PaymentResponse?> Process(Domain.PaymentRequest paymentRequest)
    {
        var mappedRequest = new PaymentRequest
        {
            CardNumber = paymentRequest.CardNumber,
            Currency = paymentRequest.Currency,
            Amount = paymentRequest.Amount,
            Cvv = paymentRequest.Cvv,
            ExpiryDate = $"{paymentRequest.ExpiryMonth}/{paymentRequest.ExpiryYear}"
        };

        var response = await _httpClient.PostAsJsonAsync("/payments", mappedRequest);

        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<Domain.PaymentResponse>();

        var body = await response.Content.ReadAsStringAsync();
        _logger.LogError("Bank Payment failed with Status code: {statusCode}, Body: {Body}", response.StatusCode, body);

        return null;
    }
}