using System.Net;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Transport;

internal sealed partial class KlarnaTransport
{
	public IDictionary<string, string> Headers(KlarnaRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();
		if (requestOptions?.IdempotencyKey != null)
			headers["Klarna-Idempotency-Key"] = requestOptions.IdempotencyKey;
		if (requestOptions?.Integrator != null)
			headers["Klarna-Integrator"] = requestOptions.Integrator;
		if (requestOptions?.IntegrationMetadata != null)
			headers["Klarna-Integration-Metadata"] = requestOptions.IntegrationMetadata;
		if (requestOptions?.PartnerCorrelationId != null)
			headers["Partner-Correlation-Id"] = requestOptions.PartnerCorrelationId;
		if (requestOptions?.UserAgent != null)
			headers["User-Agent"] = requestOptions.UserAgent;
		return headers;
	}

	static partial void Annotate(KlarnaResponse response, HttpResponseHeaders headers)
	{
		response.CorrelationId = First(headers, "Klarna-Correlation-Id");
		response.CaptureId = First(headers, "Capture-Id");
		response.RefundId = First(headers, "Refund-Id");
		response.Location = headers.Location;
	}

	private static string? First(HttpResponseHeaders headers, string name) =>
		headers.TryGetValues(name, out var values) ? values.FirstOrDefault() : null;

	private static KlarnaError ParseError(string? body, HttpStatusCode status)
	{
		var json = ReadObject(body);
		if (json?["error_code"] != null || json?["error_messages"] != null || json?["error_message"] != null)
		{
			try
			{
				var error = json.ToObject<KlarnaError>(JsonSerializer.Create(JsonSettings));
				if (error != null)
					return error;
			}
			catch (JsonException)
			{
				// the body is kept as text below
			}
		}

		return Unreadable(string.IsNullOrWhiteSpace(body) ? status.ToString() : body!);
	}

	private static KlarnaError Unreadable(string message) => new() { ErrorMessage = message };
}
