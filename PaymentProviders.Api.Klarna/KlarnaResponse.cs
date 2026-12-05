using System.Net;

namespace PaymentProviders.Api.Klarna;

/// <summary>The outcome of one Klarna call. API errors are returned here, not thrown.</summary>
public partial class KlarnaResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Klarna returned, when the call failed.</summary>
	public KlarnaError? Error { get; set; }

	/// <summary>The <c>Klarna-Correlation-Id</c> of the answer, to quote when asking Klarna about the call.</summary>
	public string? CorrelationId { get; set; }

	/// <summary>Identifier of the capture a call created, from the <c>Capture-Id</c> header.</summary>
	public string? CaptureId { get; set; }

	/// <summary>Identifier of the refund a call created, from the <c>Refund-Id</c> header.</summary>
	public string? RefundId { get; set; }

	/// <summary>Address of what a call created, from the <c>Location</c> header.</summary>
	public Uri? Location { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
