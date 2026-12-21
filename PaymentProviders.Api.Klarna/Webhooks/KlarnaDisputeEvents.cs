namespace PaymentProviders.Api.Klarna.Webhooks;

/// <summary>Event types of the disputes webhooks.</summary>
public static class KlarnaDisputeEvents
{
	public const string Initiated = "payment.dispute.state-change.initiated";

	public const string Representment = "payment.dispute.state-change.representment";

	public const string PreArbitration = "payment.dispute.state-change.pre-arbitration";

	public const string Arbitration = "payment.dispute.state-change.arbitration";

	public const string Closed = "payment.dispute.state-change.closed";

	public const string Updated = "payment.dispute.updated";
}
