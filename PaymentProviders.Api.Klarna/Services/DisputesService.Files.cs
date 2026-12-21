using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class DisputesService
{
	/// <summary>Upload an attachment for a dispute.</summary>
	/// <param name="paymentDisputeId">Identifier of the dispute.</param>
	/// <param name="file">A PDF, JPEG or PNG file.</param>
	/// <param name="fileName">Another name for the attachment; its extension must match the one of the file.</param>
	public Task<KlarnaResponse<PaymentDisputeNewAttachmentResponse>> UploadAttachmentAsync(string paymentDisputeId, KlarnaFile file, string? fileName = null, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.DisputesApi.UploadAttachment(paymentDisputeId, KlarnaTransport.Part(file), fileName, _transport.Headers(requestOptions), cancellationToken));
}
