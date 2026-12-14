namespace PaymentProviders.Api.Klarna.Webhooks;

/// <summary>Event types of the payment request webhooks.</summary>
public static class KlarnaPaymentRequestEvents
{
	/// <summary>Subscribes a webhook to every payment request event.</summary>
	public const string All = "payment.request.*";

	public const string Submitted = "payment.request.state-change.submitted";

	public const string InProgress = "payment.request.state-change.in-progress";

	public const string Canceled = "payment.request.state-change.canceled";

	public const string Completed = "payment.request.state-change.completed";

	public const string Expired = "payment.request.state-change.expired";

	public const string Declined = "payment.request.state-change.declined";

	public const string Updated = "payment.request.updated";

	/// <summary>Every event type the pattern <see cref="All"/> covers.</summary>
	public static IReadOnlyList<string> Events { get; } = new[] { Submitted, InProgress, Canceled, Completed, Expired, Declined, Updated };
}
