using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>One changed field of a partner account.</summary>
public class PartnerAccountFieldChange
{
	[JsonProperty("field")]
	public string? Field { get; set; }

	[JsonProperty("previous_value")]
	public string? PreviousValue { get; set; }

	[JsonProperty("new_value")]
	public string? NewValue { get; set; }
}
