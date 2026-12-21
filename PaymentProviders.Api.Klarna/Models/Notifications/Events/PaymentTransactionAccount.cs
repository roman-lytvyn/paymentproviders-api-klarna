using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payment account of a transaction.</summary>
public class PaymentTransactionAccount
{
	[JsonProperty("payment_account_id")]
	public string? PaymentAccountId { get; set; }

	[JsonProperty("payment_account_reference")]
	public string? PaymentAccountReference { get; set; }
}
