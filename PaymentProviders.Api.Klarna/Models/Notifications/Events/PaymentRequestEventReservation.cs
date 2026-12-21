using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>An event reservation of a payment request.</summary>
public class PaymentRequestEventReservation
{
	[JsonProperty("event_name")]
	public string? EventName { get; set; }

	[JsonProperty("event_company_name")]
	public string? EventCompanyName { get; set; }

	[JsonProperty("event_type")]
	public string? EventType { get; set; }

	[JsonProperty("starts_at")]
	public string? StartsAt { get; set; }

	[JsonProperty("ends_at")]
	public string? EndsAt { get; set; }

	[JsonProperty("venue_name")]
	public string? VenueName { get; set; }

	[JsonProperty("access_controlled_venue")]
	public bool? AccessControlledVenue { get; set; }

	[JsonProperty("address")]
	public PaymentRequestAddress? Address { get; set; }

	[JsonProperty("affiliate_name")]
	public string? AffiliateName { get; set; }

	[JsonProperty("insurances")]
	public List<PaymentRequestInsurance>? Insurances { get; set; }
}
