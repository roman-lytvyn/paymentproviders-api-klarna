using System.Text;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Klarna.Models;

namespace PaymentProviders.Api.Klarna.UnitTests;

public class RequestTests
{
	[Test]
	public async Task Session_is_posted_as_snake_case_json()
	{
		var stub = new StubHandler();

		await stub.Client().Sessions.CreateAsync(new SessionCreate
		{
			PurchaseCountry = "SE",
			PurchaseCurrency = "SEK",
			OrderAmount = 5000,
			OrderLines = new List<OrderLine> { new() { Name = "Mug", Quantity = 1, UnitPrice = 5000, TotalAmount = 5000 } }
		});

		var request = stub.Requests.Single();
		TestClient.AssertSignedIn(request);
		Assert.That(request.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(request.RequestUri!.AbsolutePath, Is.EqualTo("/payments/v1/sessions"));
		Assert.That(JToken.DeepEquals(JObject.Parse(stub.Bodies.Single()), JObject.Parse(
			"{\"purchase_country\":\"SE\",\"purchase_currency\":\"SEK\",\"order_amount\":5000," +
			"\"order_lines\":[{\"name\":\"Mug\",\"quantity\":1,\"unit_price\":5000,\"total_amount\":5000}]}")), Is.True, stub.Bodies.Single());
	}

	[Test]
	public async Task List_options_become_the_query()
	{
		var stub = new StubHandler();

		await stub.Client().Payouts.GetSummaryAsync("2026-01-01", "2026-01-31", new PayoutsGetSummaryOptions { CurrencyCode = "EUR" });

		var request = stub.Requests.Single();
		Assert.That(request.RequestUri!.AbsolutePath, Is.EqualTo("/settlements/v1/payouts/summary"));
		Assert.That(request.RequestUri.Query, Does.Contain("start_date=2026-01-01").And.Contain("end_date=2026-01-31")
			.And.Contain("currency_code=EUR"));
	}

	[Test]
	public async Task Identifiers_are_escaped_in_the_path()
	{
		var stub = new StubHandler();

		await stub.Client().Orders.GetAsync("order_1/../x");

		Assert.That(stub.Requests.Single().RequestUri!.AbsoluteUri, Does.EndWith("/ordermanagement/v1/orders/order_1%2F..%2Fx"));
	}

	[Test]
	public async Task Request_options_become_headers()
	{
		var stub = new StubHandler();

		await stub.Client().Captures.CreateAsync("order-1", new CaptureObject { CapturedAmount = 100 }, new KlarnaRequestOptions
		{
			IdempotencyKey = "key-1",
			Integrator = "integrator-1"
		});

		var headers = stub.Requests.Single().Headers;
		Assert.That(headers.GetValues("Klarna-Idempotency-Key").Single(), Is.EqualTo("key-1"));
		Assert.That(headers.GetValues("Klarna-Integrator").Single(), Is.EqualTo("integrator-1"));
		Assert.That(headers.Contains("Partner-Correlation-Id"), Is.False);
	}

	[Test]
	public async Task Attachment_is_uploaded_as_a_form()
	{
		var stub = new StubHandler();
		using var content = new MemoryStream(Encoding.ASCII.GetBytes("%PDF-sample"));

		await stub.Client().Disputes.UploadAttachmentAsync("dispute-1", new KlarnaFile(content, "proof.pdf"), "delivery.pdf");

		var request = stub.Requests.Single();
		TestClient.AssertSignedIn(request);
		Assert.That(request.RequestUri!.AbsolutePath, Is.EqualTo("/v4/payment/disputes/dispute-1/attachments"));
		Assert.That(stub.ContentTypes.Single(), Does.StartWith("multipart/form-data"));
		Assert.That(stub.Bodies.Single(), Does.Contain("proof.pdf").And.Contain("filename").And.Contain("delivery.pdf")
			.And.Contain("application/pdf").And.Contain("%PDF-sample"));
	}

	[Test]
	public async Task Card_settlement_is_read_with_the_key_id()
	{
		var stub = new StubHandler();

		await stub.Client().MerchantCards.GetSettlementByOrderAsync("order-1", "key-id-1");

		var request = stub.Requests.Single();
		TestClient.AssertSignedIn(request);
		Assert.That(request.RequestUri!.AbsolutePath, Is.EqualTo("/merchantcard/v3/settlements/order/order-1"));
		Assert.That(request.Headers.GetValues("KeyId").Single(), Is.EqualTo("key-id-1"));
	}
}
