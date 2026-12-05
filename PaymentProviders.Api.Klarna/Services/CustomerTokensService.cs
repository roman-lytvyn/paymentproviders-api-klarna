using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class CustomerTokensService
{
    private readonly KlarnaTransport _transport;

    internal CustomerTokensService(KlarnaTransport transport) => _transport = transport;

    /// <summary>Get customer token.</summary>
    public Task<KlarnaResponse<CustomerToken>> GetAsync(string customerToken, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerTokensApi.Get(customerToken, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create an order with a customer token.</summary>
    public Task<KlarnaResponse<Order>> CreateOrderAsync(string customerToken, CustomerTokenOrder? request = null, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerTokensApi.CreateOrder(customerToken, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update customer token status.</summary>
    public Task<KlarnaResponse> UpdateStatusAsync(string customerToken, CustomerTokenStatusUpdateRequest? request = null, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CustomerTokensApi.UpdateStatus(customerToken, request, _transport.Headers(requestOptions), cancellationToken));
}
