using System.Net;
using PaymentProviders.Api.Klarna.Models;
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
		var webhook = KlarnaWebhookReader.Parse(
			"{\"metadata\":{\"event_type\":\"payment.dispute.state-change.initiated\",\"event_id\":\"event-1\",\"event_version\":\"v1\"," +
			"\"occurred_at\":\"2026-01-01T00:00:00Z\",\"webhook_id\":\"webhook-1\",\"merchant_id\":\"merchant-1\",\"live\":false}," +
			"\"payload\":{\"payment_dispute_id\":\"dispute-1\",\"state\":\"INITIATED\"}}");

		Assert.That(webhook, Is.Not.Null);
		Assert.That(webhook!.Metadata!.EventType, Is.EqualTo(KlarnaDisputeEvents.Initiated));
		Assert.That(webhook.Metadata.OccurredAt, Is.EqualTo("2026-01-01T00:00:00Z"));
		Assert.That(webhook.Metadata.Live, Is.False);
		Assert.That(webhook.Dispute!.PaymentDisputeId, Is.EqualTo("dispute-1"));
		Assert.That(webhook.Dispute.State, Is.EqualTo(PaymentDisputeState.Initiated));
		Assert.That(webhook.PaymentRequest, Is.Null);
	}

	[TestCase(null)]
	[TestCase("")]
	[TestCase("not json")]
	[TestCase("[1]")]
	[TestCase("{\"order_id\":\"order-1\"}")]
	public void Anything_else_is_not_a_webhook(string? body) =>
		Assert.That(KlarnaWebhookReader.Parse(body), Is.Null);

	[Test]
	public void Unknown_events_keep_the_metadata_only()
	{
		var webhook = KlarnaWebhookReader.Parse("{\"metadata\":{\"event_type\":\"order.updated\"},\"payload\":{\"id\":\"order-1\"}}");

		Assert.That(webhook!.Metadata!.EventType, Is.EqualTo("order.updated"));
		Assert.That(webhook.Dispute, Is.Null);
		Assert.That(webhook.PaymentRequest, Is.Null);
	}
}
