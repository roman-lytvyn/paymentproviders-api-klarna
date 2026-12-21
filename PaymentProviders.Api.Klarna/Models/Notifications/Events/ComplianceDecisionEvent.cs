using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payload of <c>partner.compliance.decision.*</c>.</summary>
public class ComplianceDecisionEvent
{
	[JsonProperty("decision_id")]
	public string? DecisionId { get; set; }

	[JsonProperty("decision_type")]
	public string? DecisionType { get; set; }

	[JsonProperty("account_id")]
	public string? AccountId { get; set; }

	[JsonProperty("product_instance_id")]
	public string? ProductInstanceId { get; set; }

	[JsonProperty("created_at")]
	public string? CreatedAt { get; set; }
}
