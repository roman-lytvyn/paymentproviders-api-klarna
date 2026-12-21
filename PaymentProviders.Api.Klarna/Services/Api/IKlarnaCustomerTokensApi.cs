using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using Refit;

namespace PaymentProviders.Api.Klarna.Services.Api;

internal interface IKlarnaCustomerTokensApi
{
    [Get("/customer-token/v1/tokens/{customerToken}")]
    Task<ApiResponse<CustomerToken>> Get(string customerToken, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customer-token/v1/tokens/{customerToken}/order")]
    Task<ApiResponse<Order>> CreateOrder(string customerToken, [Body] CustomerTokenOrder? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/customer-token/v1/tokens/{customerToken}/status")]
    Task<ApiResponse<string>> UpdateStatus(string customerToken, [Body] CustomerTokenStatusUpdateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
