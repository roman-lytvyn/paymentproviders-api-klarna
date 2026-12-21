using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Refit;

namespace PaymentProviders.Api.Klarna.Transport;

internal sealed partial class KlarnaTransport
{
	internal static readonly JsonSerializerSettings JsonSettings = new()
	{
		NullValueHandling = NullValueHandling.Ignore,
		DateParseHandling = DateParseHandling.None
	};

	private readonly KlarnaApiSettings _settings;

	public KlarnaTransport(KlarnaApiSettings settings, Func<string, HttpClient> client)
	{
		_settings = settings;
		var refitSettings = new RefitSettings { ContentSerializer = new NewtonsoftJsonContentSerializer(JsonSettings) };
		CreateApis(client, refitSettings);
		CreateNotificationsApi(client, refitSettings);
	}

	public async Task<KlarnaResponse<T>> SendAsync<T>(Task<ApiResponse<T>> call)
	{
		using var response = await call.ConfigureAwait(false);

		var result = Start<KlarnaResponse<T>>(response.StatusCode, response.Headers);
		if (!response.IsSuccessStatusCode)
			Fail(result, response.Error?.Content);
		else if (response.Error != null)
			result.Error = Unreadable(response.Error.InnerException?.Message ?? response.Error.Message);
		else
			result.Value = response.Content;

		return result;
	}

	public async Task<KlarnaResponse> SendEmptyAsync(Task<ApiResponse<string>> call)
	{
		using var response = await call.ConfigureAwait(false);

		var result = Start<KlarnaResponse>(response.StatusCode, response.Headers);
		if (!response.IsSuccessStatusCode)
			Fail(result, response.Error?.Content);

		return result;
	}

	/// <summary>An answer that is a file.</summary>
	public async Task<KlarnaResponse<byte[]>> SendBytesAsync(Task<ApiResponse<HttpContent>> call)
	{
		using var response = await call.ConfigureAwait(false);

		var result = Start<KlarnaResponse<byte[]>>(response.StatusCode, response.Headers);
		if (!response.IsSuccessStatusCode)
			Fail(result, response.Error?.Content);
		else if (response.Content != null)
			result.Value = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);

		return result;
	}

	private static TResponse Start<TResponse>(HttpStatusCode status, HttpResponseHeaders headers) where TResponse : KlarnaResponse, new()
	{
		var result = new TResponse { StatusCode = status };
		Annotate(result, headers);
		return result;
	}

	static partial void Annotate(KlarnaResponse response, HttpResponseHeaders headers);

	private static void Fail(KlarnaResponse result, string? body) => result.Error = ParseError(body, result.StatusCode);

	/// <summary>The body as a JSON object, or <c>null</c> when it is something else.</summary>
	private static JObject? ReadObject(string? body)
	{
		try
		{
			return string.IsNullOrEmpty(body) ? null : JsonConvert.DeserializeObject<JObject>(body!, JsonSettings);
		}
		catch (JsonException)
		{
			return null;
		}
	}
}
