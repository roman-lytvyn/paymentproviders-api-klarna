using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>One billing plan of a subscription.</summary>
public class PaymentRequestBillingPlan
{
	[JsonProperty("billing_amount")]
	public long? BillingAmount { get; set; }

	[JsonProperty("currency")]
	public string? Currency { get; set; }

	[JsonProperty("from")]
	public string? From { get; set; }

	[JsonProperty("interval")]
	public string? Interval { get; set; }

	[JsonProperty("interval_frequency")]
	public int? IntervalFrequency { get; set; }
}
