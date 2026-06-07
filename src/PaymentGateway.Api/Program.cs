
using System.Text.Json.Serialization;

using Microsoft.AspNetCore.Mvc;

using PaymentGateway.Api.Controllers;
using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Payments;
using PaymentGateway.Payments.Infrastructure;
using PaymentGateway.Payments.Infrastructure.Config;
using PaymentGateway.Payments.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddControllers()
    .AddJsonOptions(options => 
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = HandleInvalidModelState;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<PaymentClientConfig>(builder.Configuration.GetSection("PaymentClientConfig"));
builder.Services.AddSingleton<IPaymentsRepository, PaymentsRepository>();
builder.Services.AddSingleton<IPaymentsProcessor, PaymentsProcessor>();
builder.Services.AddHttpClient<IPaymentClient, BankPaymentClient>(
    client =>
    {
        client.DefaultRequestHeaders.UserAgent.ParseAdd("payment-gateway/1.0");
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

static IActionResult HandleInvalidModelState(ActionContext context)
{
    var logger = context.HttpContext.RequestServices.GetService<ILogger<PaymentsController>>();
    logger.LogWarning("Payment process called with invalid request");

    var errors = context.ModelState.ToDictionary(
        kvp => kvp.Key,
        kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray()
    );
    var problemDetails = new ValidationError(PaymentStatus.Rejected, errors);
    return new BadRequestObjectResult(problemDetails);
}

public partial class Program { }