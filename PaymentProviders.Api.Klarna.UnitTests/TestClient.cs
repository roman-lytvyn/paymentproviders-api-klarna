namespace PaymentProviders.Api.Klarna.UnitTests;

public static class TestClient
{
	public static KlarnaApiClient Client(this StubHandler stub) =>
		new(new KlarnaApiSettings { ApiKey = "klarna_test_api_sample" }, innerHandler: stub);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.Headers.Authorization!.ToString(), Is.EqualTo("Basic klarna_test_api_sample"));
		Assert.That(request.RequestUri!.Host, Is.AnyOf("api.playground.klarna.com", "api-global.test.klarna.com"));
	}
}
