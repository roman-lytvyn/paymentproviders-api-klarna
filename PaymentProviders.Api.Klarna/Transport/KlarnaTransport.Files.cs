using Refit;

namespace PaymentProviders.Api.Klarna.Transport;

internal sealed partial class KlarnaTransport
{
	/// <summary>The part of a multipart request that carries a file.</summary>
	public static StreamPart Part(KlarnaFile file)
	{
		if (file == null)
			throw new ArgumentNullException(nameof(file));

		return new StreamPart(file.Content, file.FileName, file.ContentType ?? MediaType(file.FileName));
	}

	private static string MediaType(string fileName) => Path.GetExtension(fileName).ToLowerInvariant() switch
	{
		".jpg" or ".jpeg" => "image/jpeg",
		".png" => "image/png",
		".pdf" => "application/pdf",
		_ => "application/octet-stream"
	};
}
