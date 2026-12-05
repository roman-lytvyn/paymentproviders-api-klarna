using System.Collections.Generic;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>Optional query parameters of <c>Disputes.ListAsync</c>.</summary>
public class DisputesListOptions
{
    public IEnumerable<string>? OrderIds { get; set; }

    public IEnumerable<string>? PaymentTransactionIds { get; set; }

    public IEnumerable<string>? ProductIds { get; set; }

    public IEnumerable<string>? MerchantIds { get; set; }

    /// <seealso cref="PaymentDisputeState"/>
    public IEnumerable<string>? State { get; set; }

    /// <seealso cref="PaymentDisputeReason"/>
    public IEnumerable<string>? Reason { get; set; }

    /// <seealso cref="DisputesListSortBy"/>
    public IEnumerable<string>? SortBy { get; set; }

    public IEnumerable<string>? PurchaseReferences { get; set; }

    public string? CreatedAtStart { get; set; }

    public string? CreatedAtEnd { get; set; }

    public string? ClosedAtStart { get; set; }

    public string? ClosedAtEnd { get; set; }

    public string? UpdatedAtStart { get; set; }

    public string? UpdatedAtEnd { get; set; }

    public long? Size { get; set; }

    public string? StartingAfter { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        KlarnaQuery.From(null)
            .AddEach("order_ids", OrderIds)
            .AddEach("payment_transaction_ids", PaymentTransactionIds)
            .AddEach("product_ids", ProductIds)
            .AddEach("merchant_ids", MerchantIds)
            .AddEach("state", State)
            .AddEach("reason", Reason)
            .AddJoined("sort_by", SortBy)
            .AddEach("purchase_references", PurchaseReferences)
            .Add("created_at_start", CreatedAtStart)
            .Add("created_at_end", CreatedAtEnd)
            .Add("closed_at_start", ClosedAtStart)
            .Add("closed_at_end", ClosedAtEnd)
            .Add("updated_at_start", UpdatedAtStart)
            .Add("updated_at_end", UpdatedAtEnd)
            .Add("size", Size)
            .Add("starting_after", StartingAfter)
            .Values;
}
