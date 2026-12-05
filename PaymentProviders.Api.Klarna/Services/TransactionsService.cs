using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class TransactionsService
{
    private readonly KlarnaTransport _transport;

    internal TransactionsService(KlarnaTransport transport) => _transport = transport;

    /// <summary>List transactions in a payout.</summary>
    public Task<KlarnaResponse<TransactionCollection>> ListAsync(TransactionsListOptions? options = null, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.List(KlarnaQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
