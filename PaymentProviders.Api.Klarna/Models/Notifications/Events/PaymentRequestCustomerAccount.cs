using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>An account the customer has with the merchant.</summary>
public class PaymentRequestCustomerAccount
{
	[JsonProperty("account_identifier")]
	public string? AccountIdentifier { get; set; }

	[JsonProperty("account_provider_url")]
	public string? AccountProviderUrl { get; set; }

	[JsonProperty("given_name")]
	public string? GivenName { get; set; }

	[JsonProperty("family_name")]
	public string? FamilyName { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("email_last_verified_at")]
	public string? EmailLastVerifiedAt { get; set; }

	[JsonProperty("phone")]
	public string? Phone { get; set; }

	[JsonProperty("phone_last_verified_at")]
	public string? PhoneLastVerifiedAt { get; set; }

	[JsonProperty("loyalty_level")]
	public string? LoyaltyLevel { get; set; }

	[JsonProperty("created_at")]
	public string? CreatedAt { get; set; }

	[JsonProperty("updated_at")]
	public string? UpdatedAt { get; set; }

	[JsonProperty("last_login")]
	public PaymentRequestLastLogin? LastLogin { get; set; }

	[JsonProperty("purchase_history")]
	public List<PaymentRequestPurchaseHistory>? PurchaseHistory { get; set; }
}
