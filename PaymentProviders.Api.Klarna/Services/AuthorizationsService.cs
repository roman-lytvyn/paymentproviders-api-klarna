using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class AuthorizationsService
{
    private readonly KlarnaTransport _transport;

    internal AuthorizationsService(KlarnaTransport transport) => _transport = transport;

    /// <summary>Cancel an authorization.</summary>
    public Task<KlarnaResponse> CancelAsync(string authorizationToken, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.AuthorizationsApi.Cancel(authorizationToken, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create an order.</summary>
    public Task<KlarnaResponse<Order>> CreateOrderAsync(string authorizationToken, CreateOrderRequest? request = null, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AuthorizationsApi.CreateOrder(authorizationToken, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Generate a customer token.</summary>
    public Task<KlarnaResponse<CustomerTokenCreationResponse>> CreateCustomerTokenAsync(string authorizationToken, CustomerTokenCreationRequest? request = null, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AuthorizationsApi.CreateCustomerToken(authorizationToken, request, _transport.Headers(requestOptions), cancellationToken));
}
