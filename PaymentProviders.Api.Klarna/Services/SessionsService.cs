using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class SessionsService
{
    private readonly KlarnaTransport _transport;

    internal SessionsService(KlarnaTransport transport) => _transport = transport;

    /// <summary>Create a session.</summary>
    public Task<KlarnaResponse<MerchantSession>> CreateAsync(SessionCreate request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SessionsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get details about a session.</summary>
    public Task<KlarnaResponse<SessionRead>> GetAsync(string sessionId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SessionsApi.Get(sessionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update a session.</summary>
    public Task<KlarnaResponse> UpdateAsync(string sessionId, Session request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.SessionsApi.Update(sessionId, request, _transport.Headers(requestOptions), cancellationToken));
}
