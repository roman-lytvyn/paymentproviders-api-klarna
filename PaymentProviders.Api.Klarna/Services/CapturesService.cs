using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class CapturesService
{
    private readonly KlarnaTransport _transport;

    internal CapturesService(KlarnaTransport transport) => _transport = transport;

    /// <summary>List all order captures.</summary>
    public Task<KlarnaResponse<List<Capture>>> ListAsync(string orderId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CapturesApi.List(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Capture an order.</summary>
    public Task<KlarnaResponse> CreateAsync(string orderId, CaptureObject request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CapturesApi.Create(orderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get capture details.</summary>
    public Task<KlarnaResponse<Capture>> GetAsync(string orderId, string captureId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CapturesApi.Get(orderId, captureId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Extend payment due date.</summary>
    public Task<KlarnaResponse> ExtendDueDateAsync(string orderId, string captureId, ExtendDueDateRequest request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CapturesApi.ExtendDueDate(orderId, captureId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List options for extension of payment due date.</summary>
    public Task<KlarnaResponse<ExtendDueDateOptions>> GetDueDateOptionsAsync(string orderId, string captureId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CapturesApi.GetDueDateOptions(orderId, captureId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Add shipping information.</summary>
    public Task<KlarnaResponse> AddShippingInfoAsync(string orderId, string captureId, UpdateShippingInfo request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CapturesApi.AddShippingInfo(orderId, captureId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Send customer communication.</summary>
    public Task<KlarnaResponse> TriggerSendOutAsync(string orderId, string captureId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CapturesApi.TriggerSendOut(orderId, captureId, _transport.Headers(requestOptions), cancellationToken));
}
