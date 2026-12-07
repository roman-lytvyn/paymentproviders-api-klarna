using System.Net.Http.Headers;
using System.Text;
using PaymentProviders.Api.Core;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna;

/// <summary>
/// Entry point of the Klarna API. Each resource is a property with its operations; every call returns a
/// <see cref="KlarnaResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class KlarnaApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Credentials, environment, region and client options.</param>
	/// <param name="logger">Receives every request and response, including the credentials.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public KlarnaApiClient(KlarnaApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.ApiKey))
			throw new ArgumentException("ApiKey is required.", nameof(settings));

		var transportHandler = innerHandler ?? new HttpClientHandler();
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var httpClient = new HttpClient(handler) { BaseAddress = Address(settings.Environment, settings.Region) };
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Klarna", typeof(KlarnaApiClient).Assembly.GetName().Version?.ToString(3)));
		var credentials = string.IsNullOrWhiteSpace(settings.Username)
			? settings.ApiKey
			: Convert.ToBase64String(Encoding.UTF8.GetBytes($"{settings.Username}:{settings.ApiKey}"));
		httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		CreateServices(new KlarnaTransport(settings, _ => httpClient));
	}

	/// <summary>Creates a client for the playground or the production system of one region.</summary>
	public static KlarnaApiClient Create(string apiKey, KlarnaEnvironment environment = KlarnaEnvironment.Playground, KlarnaRegion region = KlarnaRegion.Europe) =>
		new(new KlarnaApiSettings { ApiKey = apiKey, Environment = environment, Region = region });

	private static Uri Address(KlarnaEnvironment environment, KlarnaRegion region)
	{
		var area = region switch
		{
			KlarnaRegion.NorthAmerica => "-na",
			KlarnaRegion.Oceania => "-oc",
			_ => ""
		};
		var system = environment == KlarnaEnvironment.Live ? "" : ".playground";
		return new Uri($"https://api{area}{system}.klarna.com");
	}
}
