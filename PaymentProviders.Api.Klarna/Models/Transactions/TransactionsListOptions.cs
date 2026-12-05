using System.Collections.Generic;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>Optional query parameters of <c>Transactions.ListAsync</c>.</summary>
public class TransactionsListOptions
{
    public string? PaymentReference { get; set; }

    public string? OrderId { get; set; }

    public long? Size { get; set; }

    public long? Offset { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        KlarnaQuery.From(null)
            .Add("payment_reference", PaymentReference)
            .Add("order_id", OrderId)
            .Add("size", Size)
            .Add("offset", Offset)
            .Values;
}
