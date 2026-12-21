using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>Why the customer protection changed.</summary>
public class CustomerProtectionReason
{
	[JsonProperty("reason_code")]
	public string? ReasonCode { get; set; }

	[JsonProperty("sub_reason_codes")]
	public List<string>? SubReasonCodes { get; set; }
}
