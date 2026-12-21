namespace PaymentProviders.Api.Klarna;

/// <summary>Headers of a single call.</summary>
public class KlarnaRequestOptions
{
	/// <summary>
	/// <c>Klarna-Idempotency-Key</c>: send the same key again to repeat a call without doing it twice. Klarna
	/// recommends a UUID.
	/// </summary>
	public string? IdempotencyKey { get; set; }

	/// <summary><c>Klarna-Integrator</c>: the solution provider that makes the call.</summary>
	public string? Integrator { get; set; }

	/// <summary><c>Klarna-Integration-Metadata</c>: details of the integration, read by the disputes API.</summary>
	public string? IntegrationMetadata { get; set; }

	/// <summary><c>Partner-Correlation-Id</c>: your own identifier of the call, read by the disputes API.</summary>
	public string? PartnerCorrelationId { get; set; }

	/// <summary><c>User-Agent</c> of the call.</summary>
	public string? UserAgent { get; set; }
}
