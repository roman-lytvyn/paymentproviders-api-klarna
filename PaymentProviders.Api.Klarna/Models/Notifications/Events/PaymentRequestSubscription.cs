using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>A subscription sold with a payment request.</summary>
public class PaymentRequestSubscription
{
	[JsonProperty("subscription_reference")]
	public string? SubscriptionReference { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("free_trial")]
	public string? FreeTrial { get; set; }

	[JsonProperty("billing_plans")]
	public List<PaymentRequestBillingPlan>? BillingPlans { get; set; }
}
