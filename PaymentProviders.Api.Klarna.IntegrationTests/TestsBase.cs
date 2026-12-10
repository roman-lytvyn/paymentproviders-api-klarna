using PaymentProviders.Api.Klarna.Models;

namespace PaymentProviders.Api.Klarna.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the Klarna playground with the credentials of a playground account. They
/// are skipped (not failed) when no key is configured, see <see cref="KlarnaTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static KlarnaApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static KlarnaApiClient Api
	{
		get
		{
			if (!KlarnaTestConfig.IsComplete)
				Assert.Ignore("Set KLARNA_API_KEY (or KLARNA_KEY_FILE) to the credentials of a Klarna playground account to run the integration tests.");

			return _client ??= new KlarnaApiClient(new KlarnaApiSettings
			{
				ApiKey = KlarnaTestConfig.ApiKey!,
				Username = KlarnaTestConfig.Username,
				Environment = KlarnaEnvironment.Playground,
				Region = KlarnaRegion.Europe,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless Klarna accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(KlarnaResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Klarna accepted a call that answers without a body.</summary>
	protected static void Ok(KlarnaResponse response) =>
		Assert.That(response.IsSuccess, Is.True, Describe(response));

	/// <summary>Fails the test unless Klarna refused the call with an error of the 4xx kind.</summary>
	protected static void Refused(KlarnaResponse response)
	{
		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(KlarnaResponse response) =>
		$"{(int)response.StatusCode}: {response.Error}";

	/// <summary>A reference that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>A payment session for one item, in a country and currency every Klarna playground account supports.</summary>
	protected static SessionCreate NewSession() => new()
	{
		PurchaseCountry = "SE",
		PurchaseCurrency = "SEK",
		Locale = "sv-SE",
		OrderAmount = 50000,
		OrderTaxAmount = 10000,
		MerchantReference1 = Unique("order"),
		OrderLines = new List<OrderLine>
		{
			new()
			{
				Type = OrderLineType.Physical,
				Reference = "tshirt-1",
				Name = "T-shirt",
				Quantity = 1,
				UnitPrice = 50000,
				TaxRate = 2500,
				TotalAmount = 50000,
				TotalTaxAmount = 10000
			}
		}
	};
}
