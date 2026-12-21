namespace PaymentProviders.Api.Klarna.Models;

/// <summary>Outcome of Klarna's fraud assessment of an order.</summary>
public static class OrderFraudStatus
{
	/// <summary>The order passed the fraud check.</summary>
	public const string Accepted = "ACCEPTED";

	/// <summary>The fraud check is still running.</summary>
	public const string Pending = "PENDING";

	/// <summary>The order failed the fraud check.</summary>
	public const string Rejected = "REJECTED";
}
