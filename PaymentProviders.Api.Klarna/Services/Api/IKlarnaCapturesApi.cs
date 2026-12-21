using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using Refit;

namespace PaymentProviders.Api.Klarna.Services.Api;

internal interface IKlarnaCapturesApi
{
    [Get("/ordermanagement/v1/orders/{orderId}/captures")]
    Task<ApiResponse<List<Capture>>> List(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/ordermanagement/v1/orders/{orderId}/captures")]
    Task<ApiResponse<string>> Create(string orderId, [Body] CaptureObject request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/ordermanagement/v1/orders/{orderId}/captures/{captureId}")]
    Task<ApiResponse<Capture>> Get(string orderId, string captureId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/ordermanagement/v1/orders/{orderId}/captures/{captureId}/extend-due-date")]
    Task<ApiResponse<string>> ExtendDueDate(string orderId, string captureId, [Body] ExtendDueDateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/ordermanagement/v1/orders/{orderId}/captures/{captureId}/extend-due-date-options")]
    Task<ApiResponse<ExtendDueDateOptions>> GetDueDateOptions(string orderId, string captureId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/ordermanagement/v1/orders/{orderId}/captures/{captureId}/shipping-info")]
    Task<ApiResponse<string>> AddShippingInfo(string orderId, string captureId, [Body] UpdateShippingInfo request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/ordermanagement/v1/orders/{orderId}/captures/{captureId}/trigger-send-out")]
    Task<ApiResponse<string>> TriggerSendOut(string orderId, string captureId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
