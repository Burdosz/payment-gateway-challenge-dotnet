using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

using FluentAssertions;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Payments.Models;

using WireMock.FluentAssertions;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace PaymentGateway.Api.Tests;

public class ProcessPaymentsTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private const int WireMockPort = 9876;

    public static readonly List<object[]> InvalidRequests = new()
    {
        new object[] { BuildPostPaymentRequest(cardNumber: "101010") },
        new object[] { BuildPostPaymentRequest(cardNumber: "abababababababab") },
        new object[] { BuildPostPaymentRequest(cardNumber: "") },
        new object[] { BuildPostPaymentRequest(cardNumber: null) },
        new object[] { BuildPostPaymentRequest(expiryYear: DateTime.MinValue.Year, expiryMonth: DateTime.MinValue.Month) },
        new object[] { BuildPostPaymentRequest(cvv: "12") },
        new object[] { BuildPostPaymentRequest(cvv: "12345") },
        new object[] { BuildPostPaymentRequest(cvv: null) },
        new object[] { BuildPostPaymentRequest(expiryMonth: 13) },
        new object[] { BuildPostPaymentRequest(currency: "JPP") },
        new []{ "{\n  \"CardNumber\" : \"1010101010101010\",\n  \"ExpiryYear\" : 2026,\n  \"Currency\" : \"GBP\",\n  \"Amount\" : 1000,\n  \"Cvv\" : \"123\"\n}" }, // No month
        new []{ "{\n  \"CardNumber\" : \"1010101010101010\",\n  \"ExpiryMonth\" : 6,\n  \"Currency\" : \"GBP\",\n  \"Amount\" : 1000,\n  \"Cvv\" : \"123\"\n}" }, // No year
        new []{ "{\n  \"CardNumber\" : \"1010101010101010\",\n  \"ExpiryMonth\" : 6,\n  \"ExpiryYear\" : 2026,\n  \"Amount\" : 1000,\n  \"Cvv\" : \"123\"\n}" }, // No currency
        new []{ "{\n  \"CardNumber\" : \"1010101010101010\",\n  \"ExpiryMonth\" : 6,\n  \"ExpiryYear\" : 2026,\n  \"Currency\" : \"GBP\",\n  \"Cvv\" : \"123\"\n}" }, //No amount
        new []{ "{\n  \"CardNumber\" : \"1010101010101010\",\n  \"ExpiryMonth\" : 6,\n  \"ExpiryYear\" : 2026,\n  \"Currency\" : \"GBP\",\n  \"Amount\" : 1000\n}" }, //No cvv
        new []{ "{\n  \"ExpiryMonth\" : 6,\n  \"ExpiryYear\" : 2026,\n  \"Currency\" : \"GBP\",\n  \"Amount\" : 1000,\n  \"Cvv\" : \"123\"\n}" }, //No card number
    };

    private readonly WireMockServer _wireMockServer;

    private readonly HttpClient _client;

    public ProcessPaymentsTests(WebApplicationFactory<Program> factory)
    {
        _wireMockServer = WireMockServer.Start(WireMockPort);

        _client = factory.WithWebHostBuilder(
                builder => builder.ConfigureAppConfiguration((context, configurationBuilder) =>
                    configurationBuilder
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.test.json", true, true)))
            .CreateClient();
    }

    [Theory]
    [InlineData(true, PaymentStatus.Authorized)]
    [InlineData(false, PaymentStatus.Declined)]
    public async Task ProcessingPayment_WhenRequestIsValid_ReturnsCorrectStatus(bool authorisedByBank, PaymentStatus expectedStatus)
    {
        var request = new PostPaymentRequest()
        {
            CardNumber = "1010101010101010",
            ExpiryMonth = 1,
            ExpiryYear = 2033,
            Amount = 1000,
            Currency = "GBP",
            Cvv = "123"
        };

        _wireMockServer
            .Given(Request.Create().WithPath("/payments").UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithBodyAsJson(new PaymentResponse()
                {
                    AuthorizationCode = Guid.NewGuid().ToString(),
                    Authorized = authorisedByBank
                }));

        var response = await _client.PostAsJsonAsync($"/api/Payments", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var paymentResponse = await response.Content.ReadFromJsonAsync<PostPaymentResponse>();
        Assert.NotNull(paymentResponse);
        Assert.Equal(expectedStatus, paymentResponse!.Status);
        Assert.Equal(request.CardNumber[^4..], paymentResponse.CardNumberLastFour);
        Assert.Equal(request.Amount, paymentResponse.Amount);
        Assert.Equal(request.Currency, paymentResponse.Currency);
        Assert.Equal(request.ExpiryMonth, paymentResponse.ExpiryMonth);
        Assert.Equal(request.ExpiryYear, paymentResponse.ExpiryYear);
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task ProcessingPayment_WhenRequestIsInValid_ReturnsRejected(string invalidPaymentRequest)
    {
        _wireMockServer
            .Given(Request.Create().WithPath("/payments").UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(500));

        var content = new StringContent(invalidPaymentRequest, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync($"/api/Payments", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().NotBe(null);
        responseContent.Should().Contain("\"status\":\"Rejected\"");
        _wireMockServer.Should().HaveReceivedNoCalls().UsingAnyMethod("When Validation fails, bank should not be called");
    }

    private static string BuildPostPaymentRequest(
        string cardNumber = "12345678912346",
        int? expiryMonth = null,
        int? expiryYear = null,
        int amount = 1000,
        string currency = "GBP",
        string cvv = "123")
    {
        expiryYear = expiryYear.HasValue ? expiryYear : DateTime.Now.Year + 1;
        expiryMonth = expiryMonth.HasValue ? expiryMonth : DateTime.Now.Month + 1;

        return JsonSerializer.Serialize(new PostPaymentRequest()
        {
            CardNumber = cardNumber,
            ExpiryMonth = expiryMonth.Value,
            ExpiryYear = expiryYear.Value,
            Amount = amount,
            Currency = currency,
            Cvv = cvv
        });
    }

    public void Dispose()
    {
        _wireMockServer.Dispose();
        _client.Dispose();
    }
}