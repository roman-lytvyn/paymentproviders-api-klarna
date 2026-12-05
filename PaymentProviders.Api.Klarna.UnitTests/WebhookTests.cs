using System.Net;
using PaymentProviders.Api.Klarna.Webhooks;

namespace PaymentProviders.Api.Klarna.UnitTests;

public class WebhookTests
{
	[Test]
	public void Documented_addresses_belong_to_their_environment()
	{
		var live = IPAddress.Parse("52.17.117.56");

		Assert.That(KlarnaCallbackSources.Contains(live, KlarnaEnvironment.Live), Is.True);
		Assert.That(KlarnaCallbackSources.Contains(live.MapToIPv6(), KlarnaEnvironment.Live), Is.True);
		Assert.That(KlarnaCallbackSources.Contains(live, KlarnaEnvironment.Playground), Is.False);
		Assert.That(KlarnaCallbackSources.Contains(IPAddress.Parse("34.242.203.160"), KlarnaEnvironment.Playground), Is.True);
		Assert.That(KlarnaCallbackSources.Contains(IPAddress.Loopback, KlarnaEnvironment.Live), Is.False);
		Assert.That(KlarnaCallbackSources.Contains(null, KlarnaEnvironment.Live), Is.False);
		Assert.That(KlarnaCallbackSources.For(KlarnaEnvironment.Live), Has.Count.EqualTo(7));
		Assert.That(KlarnaCallbackSources.For(KlarnaEnvironment.Playground), Has.Count.EqualTo(7));
	}

	[Test]
	public void Webhook_is_read()
	{
		var webhook = KlarnaWebhook.Parse(
			"{\"metadata\":{\"event_type\":\"payment.dispute.state-change.initiated\",\"event_id\":\"event-1\",\"event_version\":\"v1\"," +
			"\"occurred_at\":\"2026-01-01T00:00:00Z\",\"webhook_id\":\"webhook-1\",\"merchant_id\":\"merchant-1\",\"live\":false}," +
			"\"payload\":{\"id\":\"dispute-1\"}}");

		Assert.That(webhook, Is.Not.Null);
		Assert.That(webhook!.Metadata!.EventType, Is.EqualTo(KlarnaDisputeEvents.Initiated));
		Assert.That(webhook.Metadata.OccurredAt, Is.EqualTo("2026-01-01T00:00:00Z"));
		Assert.That(webhook.Metadata.Live, Is.False);
		Assert.That((string?)webhook.Data["payload"]["id"], Is.EqualTo("dispute-1"));
	}

	[TestCase(null)]
	[TestCase("")]
	[TestCase("not json")]
	[TestCase("[1]")]
	[TestCase("{\"order_id\":\"order-1\"}")]
	public void Anything_else_is_not_a_webhook(string? body) =>
		Assert.That(KlarnaWebhook.Parse(body), Is.Null);
}
