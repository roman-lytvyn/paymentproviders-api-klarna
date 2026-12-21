using System.Text.Json;

namespace PaymentProviders.Api.Klarna.IntegrationTests;

/// <summary>
/// Settings of the Klarna playground account the integration tests run against. Each value comes from an environment
/// variable, with a JSON key file as the fallback. The file is named by <c>KLARNA_KEY_FILE</c> and holds the members
/// named in brackets:
/// <list type="bullet">
/// <item><c>KLARNA_API_KEY</c> [<c>apiKey</c>] - the API key (password) of the playground credentials.</item>
/// <item><c>KLARNA_USERNAME</c> [<c>username</c>] - the username (UID) of the credentials; optional.</item>
/// <item><c>KLARNA_WEBHOOK_CHANNEL</c> [<c>webhookChannel</c>] - the inbox channel the registered webhook delivers to; optional.</item>
/// <item><c>KLARNA_WEBHOOK_SIGNING_KEY_ID</c> [<c>webhookSigningKeyId</c>] - the signing key of the registered webhook; optional.</item>
/// <item><c>KLARNA_WEBHOOK_SECRET</c> [<c>webhookSecret</c>] - the secret of that signing key; optional.</item>
/// </list>
/// </summary>
public static class KlarnaTestConfig
{
	public static string? ApiKey => Read("KLARNA_API_KEY", "apiKey");

	public static string? Username => Read("KLARNA_USERNAME", "username");

	public static string? WebhookChannel => Read("KLARNA_WEBHOOK_CHANNEL", "webhookChannel");

	public static string? WebhookSigningKeyId => Read("KLARNA_WEBHOOK_SIGNING_KEY_ID", "webhookSigningKeyId");

	public static string? WebhookSecret => Read("KLARNA_WEBHOOK_SECRET", "webhookSecret");

	public static bool IsComplete => ApiKey != null;

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("KLARNA_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return property.Value.GetString();
		return null;
	}
}
