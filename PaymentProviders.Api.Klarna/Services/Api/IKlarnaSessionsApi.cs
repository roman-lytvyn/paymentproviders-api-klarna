using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using Refit;

namespace PaymentProviders.Api.Klarna.Services.Api;

internal interface IKlarnaSessionsApi
{
    [Post("/payments/v1/sessions")]
    Task<ApiResponse<MerchantSession>> Create([Body] SessionCreate request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/payments/v1/sessions/{sessionId}")]
    Task<ApiResponse<SessionRead>> Get(string sessionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payments/v1/sessions/{sessionId}")]
    Task<ApiResponse<string>> Update(string sessionId, [Body] Session request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
