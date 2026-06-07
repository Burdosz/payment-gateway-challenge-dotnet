# Instructions for candidates

This is the .NET version of the Payment Gateway challenge. If you haven't already read this [README.md](https://github.com/cko-recruitment/) on the details of this exercise, please do so now. 

## Template structure
```
src/
    PaymentGateway.Api - a skeleton ASP.NET Core Web API
test/
    PaymentGateway.Api.Tests - an empty xUnit test project
imposters/ - contains the bank simulator configuration. Don't change this

.editorconfig - don't change this. It ensures a consistent set of rules for submissions when reformatting code
docker-compose.yml - configures the bank simulator
PaymentGateway.sln
```

Feel free to change the structure of the solution, use a different test library etc.

## Documentation
### Architecture
Payment gateway project structure is divided into 3 projects, utilizing onion architecture.
- **PaymentGateway.Api** - contains service setup and client facing layer, including validation layer for the incoming requests
- **PaymentGateway.Payments.Domain** - contains all the services and models that are representing the business logic. Its codebase is uncoupled from the technical details of integrations.
- **PaymentGateway.Payment.Infrastructure** - contains implementations of the services defined in the domain, that are using external data providers and contain the technical details behind the integrations.

### Assumptions
- Assumed we store only the last 4 digits of the card for security reasons.
- Assumed the set of currencies would be constant. (could have been loaded as configuration otherwise)
- Assumed the Reject status should be returned as not Ok response, since it's a validation error.
- Assumed the number of digits stored in details wouldn't change in time, but it's easily changeable.

### Considerations
- Service should handle high load of requests.
- Service should be easy to scale.
- Service should fail fast to free resources for other requests. Validation is done on Controller level, before mapping to internal objects, to fail fast.
- Service should be resilient - it should have proper retry policy on Acquiring Bank integration and handle network errors.a
- Layer responsible for integration with external data sources is designed with interoperability in mind, so it should be easy to swap e.g. `PaymentRepository` with the actual data storage integration. Currently, the repository does not handle race conditions or anything, but if it were to be used in production, it should handle it.
- Client facing API should have good and accessible documentation and clear request and response types so it is easier for clients to integrate.

### Next steps
- `BankPaymentClient` requires resiliency configuration: circuit breaker, timeout and retry policy. This could be done by using Polly library
- There are missing tests for `BankPaymentClient`. I didn't add them to save some time, but service should be tested against HttpExceptions and serialization errors.
- Service requires adding telemetry to track the transactions and success rate of endpoints. Also there could be more logging added, especially for unexpected exceptions. This includes adding traceId header for tracking the transaction flow.
- Payment processing could be exetnded to support indepotent requests with some sort of the key, so the merchant is not at risk of processing the payment twice due to any retries on their side.
- Authentication and Authorization for endpoints
- Improve validation errors when fields are missing in the request
- Disable http endpoint on the service
- Could consider changing the Date time logic with date time provider to make the tests less dependand on the current time and avoid any edge cases in time comparison.

