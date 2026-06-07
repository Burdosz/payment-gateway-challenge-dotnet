using System.Collections.Immutable;

namespace PaymentGateway.Payments.Models;

public static class IsoCurrencyCodes
{
    public const string USD = "USD";
    public const string EUR = "EUR";
    public const string GBP = "GBP";

    public static readonly ImmutableHashSet<string> IsoCurrencyCodeSet = [USD, EUR, GBP];
}