using System.Collections.Generic;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>Optional query parameters of <c>Payouts.GetSummaryAsync</c>.</summary>
public class PayoutsGetSummaryOptions
{
    public string? CurrencyCode { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        KlarnaQuery.From(null)
            .Add("currency_code", CurrencyCode)
            .Values;
}
