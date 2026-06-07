using Microsoft.AspNetCore.Mvc;

using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Payments;
using PaymentGateway.Payments.Models;

namespace PaymentGateway.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentsController : Controller
{
    private readonly IPaymentsRepository _paymentsRepository;
    private readonly IPaymentsProcessor _paymentsProcessor;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(IPaymentsRepository paymentsRepository, IPaymentsProcessor paymentsProcessor, ILogger<PaymentsController> logger)
    {
        _paymentsRepository = paymentsRepository;
        _paymentsProcessor = paymentsProcessor;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(PostPaymentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<PostPaymentResponse?>> ProcessPaymentAsync(PostPaymentRequest request)
    {
        var internalRequest = new PaymentRequest
        {
            Amount = request.Amount!.Value,
            Currency = request.Currency,
            ExpiryMonth = request.ExpiryMonth!.Value,
            ExpiryYear = request.ExpiryYear!.Value,
            CardNumber = request.CardNumber,
            Cvv = request.Cvv
        };

        var paymentDetails = await _paymentsProcessor.Process(internalRequest);
        if (paymentDetails == null)
            return new StatusCodeResult(StatusCodes.Status502BadGateway);

        var response = new PostPaymentResponse
        {
            Id = paymentDetails.Id,
            Amount = paymentDetails.Amount,
            Currency = paymentDetails.Currency,
            ExpiryMonth = paymentDetails.ExpiryMonth,
            ExpiryYear = paymentDetails.ExpiryYear,
            CardNumberLastFour = paymentDetails.CardNumberLastFour,
            Status = paymentDetails.Status,
        };

        return new OkObjectResult(response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetPaymentResponse?>> GetPaymentAsync(Guid id)
    {
        var payment = await _paymentsRepository.Get(id);
        if (payment == null)
        {
            _logger.LogWarning($"Payment with id: {id} was not found");
            return NotFound();
        }

        var response = new GetPaymentResponse
        {
            Id = payment.Id,
            Amount = payment.Amount,
            Currency = payment.Currency,
            ExpiryMonth = payment.ExpiryMonth,
            ExpiryYear = payment.ExpiryYear,
            CardNumberLastFour = payment.CardNumberLastFour,
            Status = payment.Status,
        };

        return new OkObjectResult(response);
    }
}