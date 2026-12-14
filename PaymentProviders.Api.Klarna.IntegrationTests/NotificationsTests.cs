using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Webhooks;

namespace PaymentProviders.Api.Klarna.IntegrationTests;

/// <summary>Signing keys and webhooks of the Notifications API. Everything these tests create, they delete.</summary>
public class NotificationsTests : TestsBase
{
	[Test]
	public async Task SigningKeysAndWebhooks_AreListed()
	{
		var keys = Ok(await Api.Notifications.ListSigningKeysAsync());
		Assert.That(keys.SigningKeys, Is.Not.Null);
		Assert.That(keys.SigningKeys!.All(key => !string.IsNullOrEmpty(key.SigningKeyId) && key.CreatedAt != null), Is.True);

		var webhooks = Ok(await Api.Notifications.ListWebhooksAsync());
		Assert.That(webhooks.Webhooks, Is.Not.Null);
		Assert.That(webhooks.Webhooks!.All(webhook => !string.IsNullOrEmpty(webhook.WebhookId) && webhook.EventTypes != null), Is.True);
	}

	[Test]
	public async Task SigningKeyAndWebhook_AreCreatedReadChangedAndDeleted()
	{
		var key = Ok(await Api.Notifications.CreateSigningKeyAsync());
		try
		{
			Assert.That(key.SigningKeyId, Is.Not.Null.And.Not.Empty);
			Assert.That(key.Key, Is.Not.Null.And.Not.Empty);

			var read = Ok(await Api.Notifications.GetSigningKeyAsync(key.SigningKeyId!));
			Assert.That(read.SigningKeyId, Is.EqualTo(key.SigningKeyId));
			Assert.That(read.InUse, Is.False);

			var created = Ok(await Api.Notifications.CreateWebhookAsync(new NotificationWebhookCreate
			{
				Url = "https://example.com/" + Unique("klarna-webhook"),
				EventTypes = new List<string> { KlarnaPaymentRequestEvents.Updated },
				SigningKeyId = key.SigningKeyId!
			}));
			try
			{
				Assert.That(created.WebhookId, Is.Not.Null.And.Not.Empty);
				Assert.That(created.Status, Is.EqualTo(NotificationWebhookStatus.Enabled));
				Assert.That(created.EventTypes, Is.EqualTo(new[] { KlarnaPaymentRequestEvents.Updated }));
				Assert.That(created.EventVersion, Is.EqualTo(NotificationWebhookEventVersion.V2));
				Assert.That(created.SigningKeyId, Is.EqualTo(key.SigningKeyId));
				Assert.That(Ok(await Api.Notifications.GetSigningKeyAsync(key.SigningKeyId!)).InUse, Is.True);

				var updated = Ok(await Api.Notifications.UpdateWebhookAsync(created.WebhookId!, new NotificationWebhookUpdate { Status = NotificationWebhookStatus.Disabled }));
				Assert.That(updated.Status, Is.EqualTo(NotificationWebhookStatus.Disabled));

				var read2 = Ok(await Api.Notifications.GetWebhookAsync(created.WebhookId!));
				Assert.That(read2.Status, Is.EqualTo(NotificationWebhookStatus.Disabled));
				Assert.That(Ok(await Api.Notifications.ListWebhooksAsync()).Webhooks!.Select(webhook => webhook.WebhookId), Does.Contain(created.WebhookId));
			}
			finally
			{
				Ok(await Api.Notifications.DeleteWebhookAsync(created.WebhookId!));
			}

			Refused(await Api.Notifications.GetWebhookAsync(created.WebhookId!));
		}
		finally
		{
			Ok(await Api.Notifications.DeleteSigningKeyAsync(key.SigningKeyId!));
		}

		Refused(await Api.Notifications.GetSigningKeyAsync(key.SigningKeyId!));
	}

	[Test]
	public async Task UnknownWebhook_IsRefused() =>
		Refused(await Api.Notifications.GetWebhookAsync("krn:partner:global:notification:webhook:00000000-0000-0000-0000-000000000000"));
}
