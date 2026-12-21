using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using Refit;

namespace PaymentProviders.Api.Klarna.Services.Api;

internal interface IKlarnaAuthorizationsApi
{
    [Delete("/payments/v1/authorizations/{authorizationToken}")]
    Task<ApiResponse<string>> Cancel(string authorizationToken, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payments/v1/authorizations/{authorizationToken}/order")]
    Task<ApiResponse<Order>> CreateOrder(string authorizationToken, [Body] CreateOrderRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payments/v1/authorizations/{authorizationToken}/customer-token")]
    Task<ApiResponse<CustomerTokenCreationResponse>> CreateCustomerToken(string authorizationToken, [Body] CustomerTokenCreationRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
