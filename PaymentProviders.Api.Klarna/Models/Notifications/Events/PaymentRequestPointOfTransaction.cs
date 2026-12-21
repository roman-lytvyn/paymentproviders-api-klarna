using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>Where the transaction happens.</summary>
public class PaymentRequestPointOfTransaction
{
	[JsonProperty("referrers")]
	public List<string>? Referrers { get; set; }

	[JsonProperty("terminal_id")]
	public string? TerminalId { get; set; }

	[JsonProperty("terminal_reference")]
	public string? TerminalReference { get; set; }
}
