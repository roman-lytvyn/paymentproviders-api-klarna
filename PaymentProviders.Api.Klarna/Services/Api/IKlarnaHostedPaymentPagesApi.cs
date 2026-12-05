using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using Refit;

namespace PaymentProviders.Api.Klarna.Services.Api;

internal interface IKlarnaHostedPaymentPagesApi
{
    [Post("/hpp/v1/sessions")]
    Task<ApiResponse<SessionCreationResponseV1>> Create([Body] SessionCreationRequestV1 request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/hpp/v1/sessions/{sessionId}")]
    Task<ApiResponse<SessionResponseV1>> Get(string sessionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/hpp/v1/sessions/{sessionId}")]
    Task<ApiResponse<string>> Disable(string sessionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/hpp/v1/sessions/{sessionId}/distribution")]
    Task<ApiResponse<string>> Distribute(string sessionId, [Body] DistributionRequestV1 request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
