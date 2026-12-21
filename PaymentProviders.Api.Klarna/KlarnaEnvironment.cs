namespace PaymentProviders.Api.Klarna;

/// <summary>Which Klarna system the calls go to. Each one has API keys of its own.</summary>
public enum KlarnaEnvironment
{
	/// <summary>The test system, <c>api.playground.klarna.com</c> and its regional addresses.</summary>
	Playground,

	/// <summary>The production system, <c>api.klarna.com</c> and its regional addresses.</summary>
	Live
}
