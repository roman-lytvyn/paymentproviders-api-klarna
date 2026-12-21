using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class DisputesService
{
    private readonly KlarnaTransport _transport;

    internal DisputesService(KlarnaTransport transport) => _transport = transport;

    /// <summary>Self onboarding for merchants.</summary>
    public Task<KlarnaResponse> EnrollMerchantAsync(string merchantId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.DisputesApi.EnrollMerchant(merchantId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Self onboarding for partners.</summary>
    public Task<KlarnaResponse> EnrollPartnerAsync(string partnerId, SelfOnboardPartnerRequestPayload request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.DisputesApi.EnrollPartner(partnerId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List disputes.</summary>
    public Task<KlarnaResponse<DisputesList>> ListAsync(DisputesListOptions? options = null, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.List(KlarnaQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get dispute.</summary>
    public Task<KlarnaResponse<PaymentDisputeBody>> GetAsync(string paymentDisputeId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Get(paymentDisputeId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Accept dispute loss.</summary>
    public Task<KlarnaResponse> AcceptLossAsync(string paymentDisputeId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.DisputesApi.AcceptLoss(paymentDisputeId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Respond to representment request.</summary>
    public Task<KlarnaResponse<PaymentDisputeEvidenceRequestResponse>> RespondAsync(string paymentDisputeId, PaymentDisputeRespondToEvidenceRequestPayload request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Respond(paymentDisputeId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Appeal pre-arbitration decision.</summary>
    public Task<KlarnaResponse<PaymentDisputeAppealResponse>> AppealAsync(string paymentDisputeId, DisputesAppealRequest request, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Appeal(paymentDisputeId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Download dispute attachment.</summary>
    public Task<KlarnaResponse<byte[]>> GetAttachmentAsync(string paymentDisputeId, string paymentDisputeAttachmentId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendBytesAsync(_transport.DisputesApi.GetAttachment(paymentDisputeId, paymentDisputeAttachmentId, _transport.Headers(requestOptions), cancellationToken));
}
