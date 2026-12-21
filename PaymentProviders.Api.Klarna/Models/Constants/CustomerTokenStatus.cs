namespace PaymentProviders.Api.Klarna.Models;

/// <summary>Status of a customer token.</summary>
public static class CustomerTokenStatus
{
	/// <summary>The token can be used to create orders.</summary>
	public const string Active = "ACTIVE";

	/// <summary>The token was cancelled.</summary>
	public const string Cancelled = "CANCELLED";
}
