using System.Net;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Webhooks;

namespace PaymentProviders.Api.Klarna.UnitTests;

public class NotificationsTests
{
	private const string WebhookId = "krn:partner:global:notification:webhook:w-1";

	[TestCase(KlarnaEnvironment.Playground, KlarnaRegion.Europe, "api-global.test.klarna.com")]
	[TestCase(KlarnaEnvironment.Playground, KlarnaRegion.Oceania, "api-global.test.klarna.com")]
	[TestCase(KlarnaEnvironment.Live, KlarnaRegion.NorthAmerica, "api-global.klarna.com")]
	public async Task Environment_chooses_the_global_address(KlarnaEnvironment environment, KlarnaRegion region, string host)
	{
		var stub = new StubHandler();
		var client = new KlarnaApiClient(new KlarnaApiSettings { ApiKey = "key", Environment = environment, Region = region }, innerHandler: stub);

		await client.Notifications.ListWebhooksAsync();
		await client.Orders.GetAsync("order-1");

		Assert.That(stub.Requests[0].RequestUri!.Host, Is.EqualTo(host));
		Assert.That(stub.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/v2/notification/webhooks"));
		Assert.That(stub.Requests[1].RequestUri!.Host, Does.StartWith("api"));
		Assert.That(stub.Requests[1].RequestUri!.Host, Is.Not.EqualTo(host));
		Assert.That(stub.Requests[0].Headers.Authorization, Is.EqualTo(stub.Requests[1].Headers.Authorization));
	}

	[Test]
	public async Task Signing_key_is_created_and_read()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.Created,
			"{\"signing_key_id\":\"key-1\",\"signing_key\":\"secret-1\",\"created_at\":\"2026-01-01T00:00:00Z\"}"));

		var response = await stub.Client().Notifications.CreateSigningKeyAsync();

		Assert.That(stub.Requests.Single().Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(response.Value!.SigningKeyId, Is.EqualTo("key-1"));
		Assert.That(response.Value.Key, Is.EqualTo("secret-1"));
	}

	[Test]
	public async Task Signing_keys_are_listed()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK,
			"{\"signing_keys\":[{\"signing_key_id\":\"key-1\",\"in_use\":true,\"created_at\":\"2026-01-01T00:00:00Z\"}]}"));

		var response = await stub.Client().Notifications.ListSigningKeysAsync();

		var key = response.Value!.SigningKeys!.Single();
		Assert.That(key.SigningKeyId, Is.EqualTo("key-1"));
		Assert.That(key.InUse, Is.True);
	}

	[Test]
	public async Task Webhook_is_created_with_the_documented_body()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.Created,
			"{\"webhook_id\":\"webhook-1\",\"url\":\"https://example.com/hook\",\"event_types\":[\"payment.request.*\"],\"event_version\":\"v2\"," +
			"\"signing_key_id\":\"key-1\",\"status\":\"ENABLED\",\"created_at\":\"2026-01-01T00:00:00Z\",\"updated_at\":\"2026-01-01T00:00:00Z\"}"));

		var response = await stub.Client().Notifications.CreateWebhookAsync(new NotificationWebhookCreate
		{
			Url = "https://example.com/hook",
			EventTypes = new List<string> { KlarnaPaymentRequestEvents.All },
			SigningKeyId = "key-1"
		});

		var body = JObject.Parse(stub.Bodies.Single());
		Assert.That(body.Properties().Select(property => property.Name), Is.EquivalentTo(new[] { "url", "event_types", "event_version", "signing_key_id" }));
		Assert.That((string?)body["event_version"], Is.EqualTo("v2"));
		Assert.That(body["event_types"]!.Values<string>(), Is.EqualTo(new[] { "payment.request.*" }));
		Assert.That(response.Value!.WebhookId, Is.EqualTo("webhook-1"));
		Assert.That(response.Value.Status, Is.EqualTo(NotificationWebhookStatus.Enabled));
		Assert.That(response.Value.EventTypes, Is.EqualTo(new[] { "payment.request.*" }));
	}

	[Test]
	public async Task Webhook_is_updated_with_only_the_given_members()
	{
		var stub = new StubHandler();

		await stub.Client().Notifications.UpdateWebhookAsync(WebhookId, new NotificationWebhookUpdate { Status = NotificationWebhookStatus.Disabled });

		Assert.That(stub.Requests.Single().Method, Is.EqualTo(HttpMethod.Patch));
		Assert.That(Uri.UnescapeDataString(stub.Requests.Single().RequestUri!.AbsolutePath), Is.EqualTo($"/v2/notification/webhooks/{WebhookId}"));
		Assert.That(stub.Bodies.Single(), Is.EqualTo("{\"status\":\"DISABLED\"}"));
	}

	[Test]
	public async Task Deleting_answers_without_a_body()
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.NoContent));
		var notifications = stub.Client().Notifications;

		var webhook = await notifications.DeleteWebhookAsync(WebhookId);
		var key = await notifications.DeleteSigningKeyAsync("key-1");

		Assert.That(webhook.IsSuccess, Is.True);
		Assert.That(key.IsSuccess, Is.True);
		Assert.That(stub.Requests.Select(request => request.Method), Is.All.EqualTo(HttpMethod.Delete));
	}

	[Test]
	public async Task Simulating_sends_the_event_type_and_reads_the_sample()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.Accepted,
			"{\"metadata\":{\"event_id\":\"event-1\",\"event_type\":\"payment.request.state-change.completed\",\"event_version\":\"v2\",\"webhook_id\":\"webhook-1\"," +
			"\"recipient_account_id\":\"account-1\",\"live\":false},\"payload\":{\"payment_request_id\":\"request-1\",\"state\":\"COMPLETED\",\"amount\":2000,\"currency\":\"USD\"}}"));

		var response = await stub.Client().Notifications.SimulateWebhookAsync(WebhookId, KlarnaPaymentRequestEvents.Completed);

		var request = stub.Requests.Single();
		Assert.That(request.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(Uri.UnescapeDataString(request.RequestUri!.AbsolutePath), Is.EqualTo($"/v2/notification/webhooks/{WebhookId}/simulate"));
		Assert.That(JObject.Parse(stub.Bodies.Single()).ToString(Newtonsoft.Json.Formatting.None),
			Is.EqualTo("{\"event_type\":\"payment.request.state-change.completed\",\"event_version\":\"v2\"}"));
		Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Accepted));
		Assert.That(response.Value!.Metadata!.RecipientAccountId, Is.EqualTo("account-1"));
		Assert.That(response.Value.PaymentRequest!.State, Is.EqualTo("COMPLETED"));
		Assert.That(response.Value.PaymentRequest.Amount, Is.EqualTo(2000));
	}

	[Test]
	public async Task Refusal_is_parsed()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.NotFound,
			"{\"error_id\":\"id-1\",\"error_type\":\"RESOURCE_ERROR\",\"error_code\":\"RESOURCE_NOT_FOUND\",\"error_message\":\"Requested resource could not be found.\"}"));

		var response = await stub.Client().Notifications.GetWebhookAsync("missing");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error!.ErrorCode, Is.EqualTo("RESOURCE_NOT_FOUND"));
	}

	[Test]
	public void Signature_is_the_hex_hmac_of_the_raw_body()
	{
		const string body = "{\"metadata\":{\"event_type\":\"payment.request.updated\"}}";
		var signature = KlarnaWebhookSignature.Compute("secret-1", System.Text.Encoding.UTF8.GetBytes(body));

		Assert.That(signature, Does.Match("^[0-9a-f]{64}$"));
		Assert.That(KlarnaWebhookSignature.IsValid("secret-1", body, signature), Is.True);
		Assert.That(KlarnaWebhookSignature.IsValid("secret-1", body, signature.ToUpperInvariant()), Is.True);
		Assert.That(KlarnaWebhookSignature.IsValid("secret-2", body, signature), Is.False);
		Assert.That(KlarnaWebhookSignature.IsValid("secret-1", body + " ", signature), Is.False);
		Assert.That(KlarnaWebhookSignature.IsValid("secret-1", body, null), Is.False);
		Assert.That(KlarnaWebhookSignature.IsValid("secret-1", body, ""), Is.False);
		Assert.That(KlarnaWebhookSignature.IsValid("secret-1", body, signature[..10]), Is.False);
	}

	[Test]
	public void Signature_matches_the_known_hmac_sha256_vector()
	{
		// RFC 4231 test case 2.
		var signature = KlarnaWebhookSignature.Compute("Jefe", System.Text.Encoding.UTF8.GetBytes("what do ya want for nothing?"));

		Assert.That(signature, Is.EqualTo("5bdcc146bf60754e6a042426089575c75a003f089d2739839dec58b964ec3843"));
	}

	[Test]
	public void Payment_request_update_keeps_the_changed_fields()
	{
		var webhook = KlarnaWebhookReader.Parse(
			"{\"metadata\":{\"event_type\":\"payment.request.updated\",\"event_version\":\"v2\"}," +
			"\"payload\":{\"payment_request_id\":\"request-1\",\"state\":\"SUBMITTED\",\"updated_fields\":{\"currency\":\"EUR\"},\"previous_fields\":{\"currency\":\"USD\"}}}");

		Assert.That(webhook!.Dispute, Is.Null);
		Assert.That(webhook.PaymentRequest!.UpdatedFields!.Currency, Is.EqualTo("EUR"));
		Assert.That(webhook.PaymentRequest.PreviousFields!.Currency, Is.EqualTo("USD"));
	}

	[Test]
	public void Payment_request_update_reads_the_nested_purchase_data()
	{
		var webhook = KlarnaWebhookReader.Parse(
			"{\"metadata\":{\"event_type\":\"payment.request.updated\"}," +
			"\"payload\":{\"updated_fields\":{\"amount\":2100,\"supplementary_purchase_data\":{\"customer\":{\"address\":{\"city\":\"Columbus\"}," +
			"\"customer_accounts\":[{\"account_identifier\":\"acc-1\",\"last_login\":{\"login_method\":\"SMS_BY_OTP\"}}]}," +
			"\"line_items\":[{\"name\":\"Pen\",\"quantity\":2,\"unit_price\":1000}]}}}}");

		var fields = webhook!.PaymentRequest!.UpdatedFields!;
		Assert.That(fields.Amount, Is.EqualTo(2100));
		var data = fields.SupplementaryPurchaseData!;
		Assert.That(data.Customer!.Address!.City, Is.EqualTo("Columbus"));
		Assert.That(data.Customer.CustomerAccounts![0].LastLogin!.LoginMethod, Is.EqualTo("SMS_BY_OTP"));
		Assert.That(data.LineItems![0].UnitPrice, Is.EqualTo(1000));
	}

	[Test]
	public void Settlement_payout_is_read_into_its_own_model()
	{
		var webhook = KlarnaWebhookReader.Parse(
			"{\"metadata\":{\"event_type\":\"settlement.payout.failed\"}," +
			"\"payload\":{\"settlement_id\":\"s-1\",\"settlement_amount\":105300300,\"payout_details\":{\"payout_id\":\"p-1\"},\"status_reason\":\"rejected\"}}");

		Assert.That(webhook!.PaymentRequest, Is.Null);
		Assert.That(webhook.Settlement!.SettlementAmount, Is.EqualTo(105300300));
		Assert.That(webhook.Settlement.PayoutDetails!.PayoutId, Is.EqualTo("p-1"));
		Assert.That(webhook.Settlement.StatusReason, Is.EqualTo("rejected"));
	}

	[Test]
	public void Unknown_event_type_leaves_every_payload_empty()
	{
		var webhook = KlarnaWebhookReader.Parse("{\"metadata\":{\"event_type\":\"something.new\"},\"payload\":{\"a\":1}}");

		Assert.That(webhook!.Metadata!.EventType, Is.EqualTo("something.new"));
		Assert.That(webhook.Dispute, Is.Null);
		Assert.That(webhook.PaymentRequest, Is.Null);
		Assert.That(webhook.Settlement, Is.Null);
	}
}
