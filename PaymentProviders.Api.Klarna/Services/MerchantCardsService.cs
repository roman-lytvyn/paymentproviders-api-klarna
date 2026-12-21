using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class MerchantCardsService
{
    private readonly KlarnaTransport _transport;

    internal MerchantCardsService(KlarnaTransport transport) => _transport = transport;

    /// <summary>Create a card promise.</summary>
    public Task<KlarnaResponse<PromiseCreatedResponse>> CreatePromiseAsync(PromiseRequest? request = null, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCardsApi.CreatePromise(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get details of a card promise.</summary>
    public Task<KlarnaResponse<PromiseResponse>> GetPromiseAsync(string promiseId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCardsApi.GetPromise(promiseId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a card settlement.</summary>
    public Task<KlarnaResponse<SettlementResponse>> SettlePromiseAsync(SettlementRequest? request = null, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCardsApi.SettlePromise(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get order cancellation status.</summary>
    public Task<KlarnaResponse<CancelOrderRequestStatus>> GetCancellationAsync(string orderId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCardsApi.GetCancellation(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Request order cancellation.</summary>
    public Task<KlarnaResponse<CancelOrderRequestStatusCancelled>> RequestCancellationAsync(string orderId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCardsApi.RequestCancellation(orderId, _transport.Headers(requestOptions), cancellationToken));
}
