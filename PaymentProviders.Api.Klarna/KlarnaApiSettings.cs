namespace PaymentProviders.Api.Klarna;

/// <summary>Connection settings of a <see cref="KlarnaApiClient"/>.</summary>
public class KlarnaApiSettings
{
	/// <summary>API key from the Klarna portal, such as <c>klarna_test_api_...</c>.</summary>
	public string ApiKey { get; set; } = null!;

	/// <summary>
	/// The username (UID) that belongs to the credentials, when Klarna issued one. With it the client signs in with the
	/// username and the key as the password; without it the key alone is sent.
	/// </summary>
	public string? Username { get; set; }

	public KlarnaEnvironment Environment { get; set; } = KlarnaEnvironment.Playground;

	public KlarnaRegion Region { get; set; } = KlarnaRegion.Europe;

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
