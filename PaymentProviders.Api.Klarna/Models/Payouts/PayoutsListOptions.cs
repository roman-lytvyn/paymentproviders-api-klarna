using System.Collections.Generic;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>Optional query parameters of <c>Payouts.ListAsync</c>.</summary>
public class PayoutsListOptions
{
    public string? StartDate { get; set; }

    public string? EndDate { get; set; }

    public string? CurrencyCode { get; set; }

    public long? Size { get; set; }

    public long? Offset { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        KlarnaQuery.From(null)
            .Add("start_date", StartDate)
            .Add("end_date", EndDate)
            .Add("currency_code", CurrencyCode)
            .Add("size", Size)
            .Add("offset", Offset)
            .Values;
}
