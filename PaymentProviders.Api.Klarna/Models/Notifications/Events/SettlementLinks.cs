using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>Where the reports of a settlement can be fetched.</summary>
public class SettlementLinks
{
	[JsonProperty("csv_report")]
	public SettlementLink? CsvReport { get; set; }

	[JsonProperty("json_report")]
	public SettlementLink? JsonReport { get; set; }

	[JsonProperty("payout_details")]
	public SettlementLink? PayoutDetails { get; set; }
}
