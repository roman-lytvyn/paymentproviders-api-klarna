using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using Refit;

namespace PaymentProviders.Api.Klarna.Services.Api;

internal interface IKlarnaOrdersApi
{
    [Get("/ordermanagement/v1/orders/{orderId}")]
    Task<ApiResponse<MerchantOrderDto>> Get(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/ordermanagement/v1/orders/{orderId}/acknowledge")]
    Task<ApiResponse<string>> Acknowledge(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/ordermanagement/v1/orders/{orderId}/authorization")]
    Task<ApiResponse<string>> UpdateAuthorization(string orderId, [Body] UpdateAuthorization request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/ordermanagement/v1/orders/{orderId}/customer-details")]
    Task<ApiResponse<string>> UpdateCustomerDetails(string orderId, [Body] UpdateConsumer request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/ordermanagement/v1/orders/{orderId}/extend-authorization-time")]
    Task<ApiResponse<string>> ExtendAuthorizationTime(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/ordermanagement/v1/orders/{orderId}/merchant-references")]
    Task<ApiResponse<string>> UpdateMerchantReferences(string orderId, [Body] UpdateMerchantReferences request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/ordermanagement/v1/orders/{orderId}/release-remaining-authorization")]
    Task<ApiResponse<string>> ReleaseRemainingAuthorization(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/ordermanagement/v1/orders/{orderId}/shipping-info")]
    Task<ApiResponse<string>> AddShippingInfo(string orderId, [Body] UpdateShippingInfo request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/ordermanagement/v1/orders/{orderId}/cancel")]
    Task<ApiResponse<string>> Cancel(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
