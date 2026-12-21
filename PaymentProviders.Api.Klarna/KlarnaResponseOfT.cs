namespace PaymentProviders.Api.Klarna;

/// <summary>The outcome of a Klarna call that answers with a body.</summary>
public class KlarnaResponse<T> : KlarnaResponse
{
	/// <summary>The parsed body of a successful call; empty when Klarna answered without one.</summary>
	public T? Value { get; set; }
}
