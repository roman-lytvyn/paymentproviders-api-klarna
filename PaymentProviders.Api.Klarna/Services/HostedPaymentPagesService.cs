using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class HostedPaymentPagesService
{
    private readonly KlarnaTransport _transport;

    internal HostedPaymentPagesService(KlarnaTransport transport) => _transport = transport;

    /// <summary>Create an HPP session.</summary>
    public Task<KlarnaResponse<SessionCreationResponseV1>> CreateAsync(SessionCreationRequestV1 request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedPaymentPagesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get details of an HPP session.</summary>
    public Task<KlarnaResponse<SessionResponseV1>> GetAsync(string sessionId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedPaymentPagesApi.Get(sessionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Disable an HPP session.</summary>
    public Task<KlarnaResponse> DisableAsync(string sessionId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.HostedPaymentPagesApi.Disable(sessionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Distribute an HPP session.</summary>
    public Task<KlarnaResponse> DistributeAsync(string sessionId, DistributionRequestV1 request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.HostedPaymentPagesApi.Distribute(sessionId, request, _transport.Headers(requestOptions), cancellationToken));
}
