using PaymentProviders.Api.Klarna.Models;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class DisputesService
{
	/// <summary>Upload an attachment for a dispute.</summary>
	/// <param name="paymentDisputeId">Identifier of the dispute.</param>
	/// <param name="file">A PDF, JPEG or PNG file.</param>
	/// <param name="fileName">Another name for the attachment; its extension must match the one of the file.</param>
	public Task<KlarnaResponse<PaymentDisputeNewAttachmentResponse>> UploadAttachmentAsync(string paymentDisputeId, KlarnaFile file, string? fileName = null, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.UploadAsync<PaymentDisputeNewAttachmentResponse>(
			$"v4/payment/disputes/{Uri.EscapeDataString(paymentDisputeId)}/attachments", file, fileName, requestOptions, cancellationToken);
}
