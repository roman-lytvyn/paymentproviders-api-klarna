using System.Text;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Webhooks;

namespace PaymentProviders.Api.Klarna.IntegrationTests;

/// <summary>
/// Real webhook deliveries. Klarna is made to send each event type to the webhook inbox with the simulate endpoint of
/// the Notifications API; the test checks the signature of what arrives with the signing key and reads it. Skipped
/// when the inbox is not configured; the registered-webhook test also needs the webhook settings of
/// <see cref="KlarnaTestConfig"/>.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromSeconds(60);

	/// <summary>The event types a webhook can subscribe to in the playground.</summary>
	private static readonly string[] SubscribableEvents =
	{
		"partner.account.state-change.operational",
		"partner.account.change.created",
		"identity.customer-token.state-change.revoked",
		"identity.request.state-change.submitted",
		"identity.request.state-change.in-progress",
		"identity.request.state-change.completed",
		"identity.request.state-change.declined",
		"payment.transaction.state-change.authorized",
		"payment.transaction.state-change.completed",
		"payment.transaction.state-change.expired",
		"payment.transaction.state-change.closed",
		"payment.transaction.captured",
		"payment.transaction.chargeback",
		"payment.transaction.refunded",
		"payment.funding.state-change.funded",
		"payment.funding.state-change.expired",
		KlarnaDisputeEvents.Initiated,
		KlarnaDisputeEvents.Representment,
		KlarnaDisputeEvents.PreArbitration,
		KlarnaDisputeEvents.Arbitration,
		KlarnaDisputeEvents.Closed,
		"payment.dispute.updated.representment-deadline-extended",
		"settlement.report.created",
		"settlement.report.uploaded-to-sftp",
		"settlement.payout.processed",
		"settlement.payout.confirmed",
		"settlement.payout.failed",
		"partner.compliance.decision.created",
		"partner.risk.payment-account.customer-protection.state-change"
	};

	private static IEnumerable<string> PaymentRequestEvents => KlarnaPaymentRequestEvents.Events;

	private static readonly Dictionary<string, string> PaymentRequestStates = new()
	{
		[KlarnaPaymentRequestEvents.Submitted] = "SUBMITTED",
		[KlarnaPaymentRequestEvents.InProgress] = "IN_PROGRESS",
		[KlarnaPaymentRequestEvents.Canceled] = "CANCELED",
		[KlarnaPaymentRequestEvents.Completed] = "COMPLETED",
		[KlarnaPaymentRequestEvents.Expired] = "EXPIRED",
		[KlarnaPaymentRequestEvents.Declined] = "DECLINED",
		[KlarnaPaymentRequestEvents.Updated] = "SUBMITTED"
	};

	[TestCaseSource(nameof(PaymentRequestEvents))]
	public async Task RegisteredWebhook_DeliversPaymentRequestEvent(string eventType)
	{
		if (!WebhookInbox.IsConfigured || KlarnaTestConfig.WebhookChannel == null || KlarnaTestConfig.WebhookSecret == null || KlarnaTestConfig.WebhookSigningKeyId == null)
			Assert.Ignore("Set WEBHOOK_INBOX_URL, WEBHOOK_INBOX_TOKEN, KLARNA_WEBHOOK_CHANNEL, KLARNA_WEBHOOK_SIGNING_KEY_ID and KLARNA_WEBHOOK_SECRET to receive real deliveries.");

		var webhook = Ok(await Api.Notifications.ListWebhooksAsync()).Webhooks!
			.First(candidate => candidate.SigningKeyId == KlarnaTestConfig.WebhookSigningKeyId && candidate.Status == NotificationWebhookStatus.Enabled);
		await using var inbox = await WebhookInbox.ConnectToChannelAsync(KlarnaTestConfig.WebhookChannel!);

		var sample = Ok(await Api.Notifications.SimulateWebhookAsync(webhook.WebhookId!, eventType));
		var received = await ReceiveAsync(inbox, sample, KlarnaTestConfig.WebhookSigningKeyId!, KlarnaTestConfig.WebhookSecret!);

		Assert.That(received.Metadata!.EventType, Is.EqualTo(eventType));
		Assert.That(received.Metadata.WebhookId, Is.EqualTo(webhook.WebhookId));
		Assert.That(received.Metadata.Live, Is.False);
		Assert.That(received.PaymentRequest, Is.Not.Null);
		Assert.That(received.PaymentRequest!.PaymentRequestId, Is.Not.Null.And.Not.Empty);
		Assert.That(received.PaymentRequest.State, Is.EqualTo(PaymentRequestStates[eventType]));
		if (eventType == KlarnaPaymentRequestEvents.Completed)
		{
			Assert.That(received.PaymentRequest.Amount, Is.GreaterThan(0));
			Assert.That(received.PaymentRequest.Currency, Is.Not.Null.And.Not.Empty);
		}
		if (eventType == KlarnaPaymentRequestEvents.Updated)
			{
			Assert.That(received.PaymentRequest.UpdatedFields!.Currency, Is.Not.Null.And.Not.Empty);
			Assert.That(received.PaymentRequest.UpdatedFields.SupplementaryPurchaseData!.Customer, Is.Not.Null);
			Assert.That(received.PaymentRequest.PreviousFields, Is.Not.Null);
		}
	}

	private static int PayloadsSet(KlarnaWebhook webhook) => new object?[]
	{
		webhook.Dispute, webhook.PaymentRequest, webhook.PartnerAccountState, webhook.PartnerAccountChange, webhook.CustomerTokenRevoked,
		webhook.IdentityRequest, webhook.PaymentTransactionState, webhook.PaymentTransactionCaptured, webhook.PaymentTransactionChargeback,
		webhook.PaymentTransactionRefunded, webhook.PaymentFunding, webhook.Settlement, webhook.ComplianceDecision, webhook.CustomerProtection
	}.Count(p => p != null);

	[Test]
	public async Task EveryEventType_IsSimulatedSignedAndRead()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");

		var events = KlarnaPaymentRequestEvents.Events.Concat(SubscribableEvents).ToList();
		await using var inbox = await WebhookInbox.ConnectAsync("klarna");
		var key = Ok(await Api.Notifications.CreateSigningKeyAsync());
		try
		{
			var webhook = Ok(await Api.Notifications.CreateWebhookAsync(new NotificationWebhookCreate
			{
				Url = inbox.Url,
				EventTypes = events,
				SigningKeyId = key.SigningKeyId!
			}));
			try
			{
				var samples = new List<KlarnaWebhook>();
				foreach (var eventType in events)
					samples.Add(Ok(await Api.Notifications.SimulateWebhookAsync(webhook.WebhookId!, eventType)));

				foreach (var sample in samples)
				{
					var received = await ReceiveAsync(inbox, sample, key.SigningKeyId!, key.Key!);
					var eventType = received.Metadata!.EventType!;
					Assert.That(eventType, Is.EqualTo(sample.Metadata!.EventType));
					Assert.That(received.Metadata.WebhookId, Is.EqualTo(webhook.WebhookId), eventType);
					Assert.That(received.Metadata.EventVersion, Is.EqualTo(NotificationWebhookEventVersion.V2), eventType);
					Assert.That(received.Metadata.OccurredAt, Is.Not.Null.And.Not.Empty, eventType);

					Assert.That(PayloadsSet(received), Is.EqualTo(1), eventType);
					if (eventType.StartsWith("payment.request.", StringComparison.Ordinal))
						Assert.That(received.PaymentRequest?.PaymentRequestId, Is.Not.Null.And.Not.Empty, eventType);
					else if (eventType.StartsWith("payment.dispute.", StringComparison.Ordinal))
						Assert.That(received.Dispute, Is.Not.Null, eventType);
					else if (eventType.StartsWith("settlement.", StringComparison.Ordinal))
						Assert.That(received.Settlement?.SettlementId, Is.Not.Null.And.Not.Empty, eventType);
					else if (eventType == "payment.transaction.captured")
						Assert.That(received.PaymentTransactionCaptured?.CaptureAmount, Is.GreaterThan(0), eventType);
					else if (eventType == "payment.transaction.refunded")
						Assert.That(received.PaymentTransactionRefunded?.RefundAmount, Is.GreaterThan(0), eventType);
					else if (eventType == "payment.transaction.chargeback")
						Assert.That(received.PaymentTransactionChargeback?.ChargebackAmount, Is.GreaterThan(0), eventType);
					else if (eventType.StartsWith("payment.transaction.state-change.", StringComparison.Ordinal))
						Assert.That(received.PaymentTransactionState?.State, Is.Not.Null.And.Not.Empty, eventType);
					else if (eventType.StartsWith("payment.funding.", StringComparison.Ordinal))
						Assert.That(received.PaymentFunding?.PaymentFunding?.State, Is.Not.Null.And.Not.Empty, eventType);
					else if (eventType.StartsWith("identity.request.", StringComparison.Ordinal))
						Assert.That(received.IdentityRequest?.IdentityRequestId, Is.Not.Null.And.Not.Empty, eventType);
					else if (eventType.StartsWith("identity.customer-token.", StringComparison.Ordinal))
						Assert.That(received.CustomerTokenRevoked?.CustomerToken, Is.Not.Null.And.Not.Empty, eventType);
					else if (eventType.StartsWith("partner.account.state-change.", StringComparison.Ordinal))
						Assert.That(received.PartnerAccountState?.State, Is.Not.Null.And.Not.Empty, eventType);
					else if (eventType.StartsWith("partner.account.change.", StringComparison.Ordinal))
						Assert.That(received.PartnerAccountChange?.Changes, Is.Not.Null.And.Not.Empty, eventType);
					else if (eventType.StartsWith("partner.compliance.decision.", StringComparison.Ordinal))
						Assert.That(received.ComplianceDecision?.DecisionId, Is.Not.Null.And.Not.Empty, eventType);
					else if (eventType.StartsWith("partner.risk.", StringComparison.Ordinal))
						Assert.That(received.CustomerProtection?.State?.CustomerProtectionLevel, Is.Not.Null.And.Not.Empty, eventType);
				}
			}
			finally
			{
				Ok(await Api.Notifications.DeleteWebhookAsync(webhook.WebhookId!));
			}
		}
		finally
		{
			Ok(await Api.Notifications.DeleteSigningKeyAsync(key.SigningKeyId!));
		}
	}

	/// <summary>Waits for the delivery of a simulated event, checks its headers and signature and returns it read.</summary>
	private static async Task<KlarnaWebhook> ReceiveAsync(WebhookInbox inbox, KlarnaWebhook sample, string signingKeyId, string signingKey)
	{
		var eventId = sample.Metadata!.EventId;
		Assert.That(eventId, Is.Not.Null.And.Not.Empty);

		var delivery = await inbox.WaitForAsync(candidate => KlarnaWebhookReader.Parse(candidate.Text)?.Metadata?.EventId == eventId, Delivery, $"event {sample.Metadata.EventType}");

		Assert.That(delivery.Header(KlarnaWebhookSignature.SigningKeyIdHeader), Is.EqualTo(signingKeyId));
		Assert.That(KlarnaWebhookSignature.IsValid(signingKey, delivery.Body, delivery.Header(KlarnaWebhookSignature.SignatureHeader)), Is.True, "signature");
		Assert.That(KlarnaWebhookSignature.IsValid(signingKey, Encoding.UTF8.GetBytes(delivery.Text + " "), delivery.Header(KlarnaWebhookSignature.SignatureHeader)), Is.False, "signature of a changed body");
		return KlarnaWebhookReader.Parse(delivery.Text)!;
	}
}
