using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>A travel reservation of a payment request.</summary>
public class PaymentRequestTravelReservation
{
	[JsonProperty("travel_type")]
	public string? TravelType { get; set; }

	[JsonProperty("reservation_reference")]
	public string? ReservationReference { get; set; }

	[JsonProperty("departure")]
	public PaymentRequestDeparture? Departure { get; set; }

	[JsonProperty("arrival")]
	public PaymentRequestArrival? Arrival { get; set; }

	[JsonProperty("carrier_name")]
	public string? CarrierName { get; set; }

	[JsonProperty("price")]
	public long? Price { get; set; }

	[JsonProperty("currency")]
	public string? Currency { get; set; }

	[JsonProperty("ticket_class")]
	public string? TicketClass { get; set; }

	[JsonProperty("passengers")]
	public List<PaymentRequestPerson>? Passengers { get; set; }

	[JsonProperty("insurances")]
	public List<PaymentRequestInsurance>? Insurances { get; set; }

	[JsonProperty("affiliate_name")]
	public string? AffiliateName { get; set; }
}
