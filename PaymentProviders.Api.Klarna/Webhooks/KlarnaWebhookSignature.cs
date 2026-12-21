using System.Security.Cryptography;
using System.Text;

namespace PaymentProviders.Api.Klarna.Webhooks;

/// <summary>
/// Checks the signature of a webhook registered through the Notifications API. Klarna signs the raw body with
/// HMAC-SHA256 and the secret of the signing key, and sends the hex digest in <see cref="SignatureHeader"/>.
/// </summary>
public static class KlarnaWebhookSignature
{
	/// <summary>The header with the identifier of the signing key the delivery was signed with.</summary>
	public const string SigningKeyIdHeader = "Klarna-Signing-Key-Id";

	/// <summary>The header with the signature.</summary>
	public const string SignatureHeader = "Klarna-Signature";

	/// <summary>The signature of <paramref name="rawBody"/>, as lower-case hex.</summary>
	public static string Compute(string signingKey, byte[] rawBody)
	{
		if (signingKey == null)
			throw new ArgumentNullException(nameof(signingKey));
		if (rawBody == null)
			throw new ArgumentNullException(nameof(rawBody));

		using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(signingKey));
		return string.Concat(hmac.ComputeHash(rawBody).Select(value => value.ToString("x2")));
	}

	/// <summary>Whether <paramref name="signature"/> is the signature of <paramref name="rawBody"/>. Pass the body exactly as it was received.</summary>
	public static bool IsValid(string signingKey, byte[] rawBody, string? signature)
	{
		if (string.IsNullOrWhiteSpace(signature))
			return false;

		var expected = Compute(signingKey, rawBody);
		var actual = signature!.Trim().ToLowerInvariant();
		if (expected.Length != actual.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < expected.Length; i++)
			difference |= expected[i] ^ actual[i];
		return difference == 0;
	}

	/// <summary>Whether <paramref name="signature"/> is the signature of <paramref name="rawBody"/>, encoded as UTF-8.</summary>
	public static bool IsValid(string signingKey, string rawBody, string? signature) =>
		IsValid(signingKey, Encoding.UTF8.GetBytes(rawBody ?? throw new ArgumentNullException(nameof(rawBody))), signature);
}
