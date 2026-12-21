using System.Text;

namespace PaymentProviders.Api.Klarna.UnitTests;

public class ClientTests
{
	[TestCase(KlarnaEnvironment.Playground, KlarnaRegion.Europe, "api.playground.klarna.com")]
	[TestCase(KlarnaEnvironment.Playground, KlarnaRegion.NorthAmerica, "api-na.playground.klarna.com")]
	[TestCase(KlarnaEnvironment.Playground, KlarnaRegion.Oceania, "api-oc.playground.klarna.com")]
	[TestCase(KlarnaEnvironment.Live, KlarnaRegion.Europe, "api.klarna.com")]
	[TestCase(KlarnaEnvironment.Live, KlarnaRegion.NorthAmerica, "api-na.klarna.com")]
	[TestCase(KlarnaEnvironment.Live, KlarnaRegion.Oceania, "api-oc.klarna.com")]
	public async Task Environment_and_region_choose_the_address(KlarnaEnvironment environment, KlarnaRegion region, string host)
	{
		var stub = new StubHandler();
		var client = new KlarnaApiClient(new KlarnaApiSettings { ApiKey = "key", Environment = environment, Region = region }, innerHandler: stub);

		await client.Orders.GetAsync("order-1");

		Assert.That(stub.Requests.Single().RequestUri!.Host, Is.EqualTo(host));
	}

	[Test]
	public async Task Username_signs_in_with_the_key_as_the_password()
	{
		var stub = new StubHandler();
		var client = new KlarnaApiClient(new KlarnaApiSettings { ApiKey = "key", Username = "user" }, innerHandler: stub);

		await client.Orders.GetAsync("order-1");

		var authorization = stub.Requests.Single().Headers.Authorization!;
		Assert.That(authorization.Scheme, Is.EqualTo("Basic"));
		Assert.That(Encoding.UTF8.GetString(Convert.FromBase64String(authorization.Parameter!)), Is.EqualTo("user:key"));
	}

	[Test]
	public void Key_is_required() =>
		Assert.Throws<ArgumentException>(() => KlarnaApiClient.Create(""));
}
