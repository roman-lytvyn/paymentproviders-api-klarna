using PaymentProviders.Api.Klarna.Webhooks;

namespace PaymentProviders.Api.Klarna.IntegrationTests;

/// <summary>
/// Real dispute webhooks. Klarna is told its webhook address by the technical contact, not through the API, so the
/// inbox listens on the channel named by <c>KLARNA_WEBHOOK_CHANNEL</c>, the last part of the address Klarna sends to.
/// Skipped when the inbox or the channel is not configured.
/// </summary>
public class WebhookDeliveryTests
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	[Test]
	public async Task DisputeWebhook_IsReadIntoTheDispute()
	{
		if (!WebhookInbox.IsConfigured || KlarnaTestConfig.WebhookChannel == null)
			Assert.Ignore("Set WEBHOOK_INBOX_URL, WEBHOOK_INBOX_TOKEN and KLARNA_WEBHOOK_CHANNEL to receive real deliveries.");

		await using var inbox = await WebhookInbox.ConnectToChannelAsync(KlarnaTestConfig.WebhookChannel!);
		var delivery = await inbox.WaitForAsync(candidate => KlarnaWebhookReader.Parse(candidate.Text) != null, Delivery, "a dispute webhook");

		var webhook = KlarnaWebhookReader.Parse(delivery.Text)!;
		Assert.That(webhook.Metadata!.EventType, Does.StartWith("payment.dispute."));
		Assert.That(webhook.Metadata.EventId, Is.Not.Null.And.Not.Empty);
		Assert.That(webhook.Dispute, Is.Not.Null);
		Assert.That(webhook.Dispute!.PaymentDisputeId, Is.Not.Null.And.Not.Empty);
	}
}
