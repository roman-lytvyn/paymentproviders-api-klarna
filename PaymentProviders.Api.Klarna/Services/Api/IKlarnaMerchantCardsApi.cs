using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using Refit;

namespace PaymentProviders.Api.Klarna.Services.Api;

internal interface IKlarnaMerchantCardsApi
{
    [Post("/merchantcard/v3/promises")]
    Task<ApiResponse<PromiseCreatedResponse>> CreatePromise([Body] PromiseRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/merchantcard/v3/promises/{promiseId}")]
    Task<ApiResponse<PromiseResponse>> GetPromise(string promiseId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/merchantcard/v3/settlements")]
    Task<ApiResponse<SettlementResponse>> SettlePromise([Body] SettlementRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/merchantcard/v3/orders/{orderId}/cancel-request")]
    Task<ApiResponse<CancelOrderRequestStatus>> GetCancellation(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/merchantcard/v3/orders/{orderId}/cancel-request")]
    Task<ApiResponse<CancelOrderRequestStatusCancelled>> RequestCancellation(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
