using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using Refit;

namespace PaymentProviders.Api.Klarna.Services.Api;

internal interface IKlarnaDisputesApi
{
    [Post("/v4/payment/disputes/merchants/{merchantId}/enroll")]
    Task<ApiResponse<string>> EnrollMerchant(string merchantId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v4/payment/disputes/partners/{partnerId}/enroll")]
    Task<ApiResponse<string>> EnrollPartner(string partnerId, [Body] SelfOnboardPartnerRequestPayload request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v4/payment/disputes")]
    Task<ApiResponse<DisputesList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v4/payment/disputes/{paymentDisputeId}")]
    Task<ApiResponse<PaymentDisputeBody>> Get(string paymentDisputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v4/payment/disputes/{paymentDisputeId}/accept-loss")]
    Task<ApiResponse<string>> AcceptLoss(string paymentDisputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v4/payment/disputes/{paymentDisputeId}/represent")]
    Task<ApiResponse<PaymentDisputeEvidenceRequestResponse>> Respond(string paymentDisputeId, [Body] PaymentDisputeRespondToEvidenceRequestPayload request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v4/payment/disputes/{paymentDisputeId}/appeal")]
    Task<ApiResponse<PaymentDisputeAppealResponse>> Appeal(string paymentDisputeId, [Body] DisputesAppealRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v4/payment/disputes/{paymentDisputeId}/attachments/{paymentDisputeAttachmentId}/download")]
    Task<ApiResponse<HttpContent>> GetAttachment(string paymentDisputeId, string paymentDisputeAttachmentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Multipart]
    [Post("/v4/payment/disputes/{paymentDisputeId}/attachments")]
    Task<ApiResponse<PaymentDisputeNewAttachmentResponse>> UploadAttachment(string paymentDisputeId, [AliasAs("file")] StreamPart file, [AliasAs("filename")] string? fileName, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
