using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The acquiring account of a transaction.</summary>
public class PaymentTransactionAcquiringAccount
{
	[JsonProperty("payment_acquiring_account_id")]
	public string? PaymentAcquiringAccountId { get; set; }

	[JsonProperty("payment_acquiring_account_reference")]
	public string? PaymentAcquiringAccountReference { get; set; }
}
