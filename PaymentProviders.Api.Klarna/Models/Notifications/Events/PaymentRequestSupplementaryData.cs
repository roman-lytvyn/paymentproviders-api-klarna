using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>Extra purchase data of a payment request.</summary>
public class PaymentRequestSupplementaryData
{
	[JsonProperty("purchase_reference")]
	public string? PurchaseReference { get; set; }

	[JsonProperty("customer")]
	public PaymentRequestCustomer? Customer { get; set; }

	[JsonProperty("shipping")]
	public List<PaymentRequestShipping>? Shipping { get; set; }

	[JsonProperty("line_items")]
	public List<PaymentRequestLineItem>? LineItems { get; set; }

	[JsonProperty("travel_reservations")]
	public List<PaymentRequestTravelReservation>? TravelReservations { get; set; }

	[JsonProperty("lodging_reservations")]
	public List<PaymentRequestLodgingReservation>? LodgingReservations { get; set; }

	[JsonProperty("insurances")]
	public List<PaymentRequestInsurance>? Insurances { get; set; }

	[JsonProperty("vouchers")]
	public List<PaymentRequestVoucher>? Vouchers { get; set; }

	[JsonProperty("event_reservations")]
	public List<PaymentRequestEventReservation>? EventReservations { get; set; }

	[JsonProperty("subscriptions")]
	public List<PaymentRequestSubscription>? Subscriptions { get; set; }

	[JsonProperty("ondemand_service")]
	public PaymentRequestOnDemandService? OndemandService { get; set; }

	[JsonProperty("additional_data")]
	public string? AdditionalData { get; set; }
}
