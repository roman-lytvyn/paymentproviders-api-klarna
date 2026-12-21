using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using Refit;

namespace PaymentProviders.Api.Klarna.Services.Api;

internal interface IKlarnaRefundsApi
{
    [Post("/ordermanagement/v1/orders/{orderId}/refunds")]
    Task<ApiResponse<string>> Create(string orderId, [Body] RefundObject request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/ordermanagement/v1/orders/{orderId}/refunds/{refundId}")]
    Task<ApiResponse<Refund>> Get(string orderId, string refundId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
