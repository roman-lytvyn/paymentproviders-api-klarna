using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class RefundsService
{
    private readonly KlarnaTransport _transport;

    internal RefundsService(KlarnaTransport transport) => _transport = transport;

    /// <summary>Refund an order.</summary>
    public Task<KlarnaResponse> CreateAsync(string orderId, RefundObject request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.RefundsApi.Create(orderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get refund details.</summary>
    public Task<KlarnaResponse<Refund>> GetAsync(string orderId, string refundId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Get(orderId, refundId, _transport.Headers(requestOptions), cancellationToken));
}
