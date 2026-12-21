using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>A lodging reservation of a payment request.</summary>
public class PaymentRequestLodgingReservation
{
	[JsonProperty("lodging_name")]
	public string? LodgingName { get; set; }

	[JsonProperty("address")]
	public PaymentRequestAddress? Address { get; set; }

	[JsonProperty("starts_at")]
	public string? StartsAt { get; set; }

	[JsonProperty("ends_at")]
	public string? EndsAt { get; set; }

	[JsonProperty("number_of_spaces")]
	public int? NumberOfSpaces { get; set; }

	[JsonProperty("price")]
	public long? Price { get; set; }

	[JsonProperty("currency")]
	public string? Currency { get; set; }

	[JsonProperty("lodging_type")]
	public string? LodgingType { get; set; }

	[JsonProperty("guests")]
	public List<PaymentRequestPerson>? Guests { get; set; }

	[JsonProperty("host")]
	public PaymentRequestLodgingHost? Host { get; set; }

	[JsonProperty("insurances")]
	public List<PaymentRequestInsurance>? Insurances { get; set; }

	[JsonProperty("affiliate_name")]
	public string? AffiliateName { get; set; }
}
