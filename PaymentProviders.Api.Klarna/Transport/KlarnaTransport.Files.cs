using System.Net.Http.Headers;

namespace PaymentProviders.Api.Klarna.Transport;

internal sealed partial class KlarnaTransport
{
	/// <summary>Sends a file, optionally under another name.</summary>
	public Task<KlarnaResponse<T>> UploadAsync<T>(string path, KlarnaFile file, string? name,
		KlarnaRequestOptions? requestOptions, CancellationToken cancellationToken)
	{
		if (file == null)
			throw new ArgumentNullException(nameof(file));

		var part = new StreamContent(file.Content);
		part.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType ?? MediaType(file.FileName));
		var form = new MultipartFormDataContent { { part, "file", file.FileName } };
		if (name != null)
			form.Add(new StringContent(name), "filename");

		var message = new HttpRequestMessage(HttpMethod.Post, path) { Content = form };
		return SendRequestAsync<T>("default", message, requestOptions, cancellationToken);
	}

	private static string MediaType(string fileName) => Path.GetExtension(fileName).ToLowerInvariant() switch
	{
		".jpg" or ".jpeg" => "image/jpeg",
		".png" => "image/png",
		".pdf" => "application/pdf",
		_ => "application/octet-stream"
	};
}
