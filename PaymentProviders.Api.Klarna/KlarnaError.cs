using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna;

/// <summary>The error Klarna returned.</summary>
public class KlarnaError
{
	/// <summary>Code of the error.</summary>
	[JsonProperty("error_code")]
	public string? ErrorCode { get; set; }

	/// <summary>What went wrong, as sent by most of the Klarna APIs.</summary>
	[JsonProperty("error_messages")]
	public List<string>? ErrorMessages { get; set; }

	/// <summary>What went wrong, as sent by the APIs that give one message.</summary>
	[JsonProperty("error_message")]
	public string? ErrorMessage { get; set; }

	/// <summary>Identifier to quote when asking Klarna about the call.</summary>
	[JsonProperty("correlation_id")]
	public string? CorrelationId { get; set; }

	/// <summary>Identifier of the error, sent by the disputes API.</summary>
	[JsonProperty("error_id")]
	public string? ErrorId { get; set; }

	/// <summary>Type of the error, sent by the disputes API.</summary>
	[JsonProperty("error_type")]
	public string? ErrorType { get; set; }

	/// <summary>Address of the documentation of the error.</summary>
	[JsonProperty("doc_url")]
	public string? DocUrl { get; set; }

	/// <summary>The request parameters that were refused, sent by the disputes API.</summary>
	[JsonProperty("validation_errors")]
	public List<KlarnaValidationError>? ValidationErrors { get; set; }

	public override string ToString()
	{
		var messages = ErrorMessages != null ? string.Join(" ", ErrorMessages) : ErrorMessage;
		return string.Join(" ", new[] { ErrorCode, messages }.Where(text => !string.IsNullOrEmpty(text)));
	}
}
