using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class OrdersService
{
    private readonly KlarnaTransport _transport;

    internal OrdersService(KlarnaTransport transport) => _transport = transport;

    /// <summary>Get order details.</summary>
    public Task<KlarnaResponse<MerchantOrderDto>> GetAsync(string orderId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Get(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Acknowledge a Kustom checkout order.</summary>
    public Task<KlarnaResponse> AcknowledgeAsync(string orderId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.OrdersApi.Acknowledge(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update the order amount and order lines.</summary>
    public Task<KlarnaResponse> UpdateAuthorizationAsync(string orderId, UpdateAuthorization request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.OrdersApi.UpdateAuthorization(orderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update customer addresses.</summary>
    public Task<KlarnaResponse> UpdateCustomerDetailsAsync(string orderId, UpdateConsumer request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.OrdersApi.UpdateCustomerDetails(orderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Extend the authorization time.</summary>
    public Task<KlarnaResponse> ExtendAuthorizationTimeAsync(string orderId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.OrdersApi.ExtendAuthorizationTime(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update merchant references.</summary>
    public Task<KlarnaResponse> UpdateMerchantReferencesAsync(string orderId, UpdateMerchantReferences request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.OrdersApi.UpdateMerchantReferences(orderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Release an authorization.</summary>
    public Task<KlarnaResponse> ReleaseRemainingAuthorizationAsync(string orderId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.OrdersApi.ReleaseRemainingAuthorization(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Add shipping information.</summary>
    public Task<KlarnaResponse> AddShippingInfoAsync(string orderId, UpdateShippingInfo request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.OrdersApi.AddShippingInfo(orderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel an order.</summary>
    public Task<KlarnaResponse> CancelAsync(string orderId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.OrdersApi.Cancel(orderId, _transport.Headers(requestOptions), cancellationToken));
}
