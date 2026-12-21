using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>An on-demand service paid through a payment request.</summary>
public class PaymentRequestOnDemandService
{
	[JsonProperty("currency")]
	public string? Currency { get; set; }

	[JsonProperty("average_amount")]
	public long? AverageAmount { get; set; }

	[JsonProperty("minimum_amount")]
	public long? MinimumAmount { get; set; }

	[JsonProperty("maximum_amount")]
	public long? MaximumAmount { get; set; }

	[JsonProperty("purchase_interval")]
	public string? PurchaseInterval { get; set; }

	[JsonProperty("purchase_interval_frequency")]
	public int? PurchaseIntervalFrequency { get; set; }
}
