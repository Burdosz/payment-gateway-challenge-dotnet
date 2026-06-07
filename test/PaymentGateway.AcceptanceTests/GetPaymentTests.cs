using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

using PaymentGateway.Api.Controllers;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Payments;
using PaymentGateway.Payments.Infrastructure;
using PaymentGateway.Payments.Models;

namespace PaymentGateway.Api.Tests;

public class GetPaymentsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly PaymentsRepository _paymentsRepository;

    private readonly Random _random = new();

    public GetPaymentsTests(WebApplicationFactory<Program> factory)
    {
        _paymentsRepository = new PaymentsRepository();
        _client = factory
            .WithWebHostBuilder(builder =>
                builder.ConfigureTestServices(services => ((ServiceCollection)services)
                    .AddSingleton<IPaymentsRepository>(_paymentsRepository)))
            .CreateClient();
    }

    [Fact]
    public async Task RetrievesAPaymentSuccessfully()
    {
        // Arrange
        var paymentDetails = new PaymentDetails
        {
            Id = Guid.NewGuid(),
            Status = PaymentStatus.Authorized,
            ExpiryYear = _random.Next(2023, 2030),
            ExpiryMonth = _random.Next(1, 12),
            Amount = _random.Next(1, 10000),
            CardNumberLastFour = _random.Next(1111, 9999).ToString(),
            Currency = "GBP"
        };

        _paymentsRepository.Add(paymentDetails);

        // Act
        var response = await _client.GetAsync($"/api/Payments/{paymentDetails.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var paymentResponse = await response.Content.ReadFromJsonAsync<GetPaymentResponse>();
        Assert.NotNull(paymentResponse);
    }

    [Fact]
    public async Task Returns404IfPaymentNotFound()
    {
        // Arrange
        var webApplicationFactory = new WebApplicationFactory<Program>();
        var client = webApplicationFactory.CreateClient();

        // Act
        var response = await client.GetAsync($"/api/Payments/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}