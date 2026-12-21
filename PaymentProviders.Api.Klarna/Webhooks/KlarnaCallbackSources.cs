using System.Net;

namespace PaymentProviders.Api.Klarna.Webhooks;

/// <summary>
/// The addresses Klarna documents as the origin of its callbacks. Callbacks without a signature carry nothing else to
/// check, so check the sender address and read the state of what a callback names through the API before acting on it.
/// Webhooks registered through the Notifications API are signed, see <see cref="KlarnaWebhookSignature"/>.
/// </summary>
public static class KlarnaCallbackSources
{
	private static readonly string[] LiveAddresses =
	{
		"52.17.117.56", "52.17.176.198", "52.0.45.33", "52.0.46.187", "13.211.30.100", "3.104.49.49", "13.54.229.130"
	};

	private static readonly string[] PlaygroundAddresses =
	{
		"34.242.203.160", "34.242.19.4", "52.45.47.152", "34.235.91.238", "3.24.91.202", "52.62.115.68", "52.63.129.92"
	};

	public static IReadOnlyList<IPAddress> For(KlarnaEnvironment environment) =>
		(environment == KlarnaEnvironment.Live ? LiveAddresses : PlaygroundAddresses).Select(IPAddress.Parse).ToList();

	/// <summary>Whether a request from <paramref name="address"/> comes from Klarna in this environment.</summary>
	public static bool Contains(IPAddress? address, KlarnaEnvironment environment)
	{
		if (address == null)
			return false;
		if (address.IsIPv4MappedToIPv6)
			address = address.MapToIPv4();
		return For(environment).Contains(address);
	}
}
