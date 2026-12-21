namespace PaymentProviders.Api.Klarna.Models;

/// <summary>States of a payment request.</summary>
public static class PaymentRequestState
{
	/// <summary>The request was submitted.</summary>
	public const string Submitted = "SUBMITTED";

	/// <summary>The customer is completing the request.</summary>
	public const string InProgress = "IN_PROGRESS";

	/// <summary>The request was completed.</summary>
	public const string Completed = "COMPLETED";

	/// <summary>The request was canceled.</summary>
	public const string Canceled = "CANCELED";

	/// <summary>The request expired.</summary>
	public const string Expired = "EXPIRED";

	/// <summary>The request was declined.</summary>
	public const string Declined = "DECLINED";
}
