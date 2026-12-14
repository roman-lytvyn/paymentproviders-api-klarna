using System;
using System.Net.Http;
using PaymentProviders.Api.Klarna.Services.Api;
using Refit;

namespace PaymentProviders.Api.Klarna.Transport;

internal sealed partial class KlarnaTransport
{
	/// <summary>The name of the address of the Notifications API.</summary>
	internal const string NotificationsClient = "notifications";

	internal IKlarnaNotificationsApi NotificationsApi { get; private set; } = null!;

	private void CreateNotificationsApi(Func<string, HttpClient> client, RefitSettings refitSettings) =>
		NotificationsApi = RestService.For<IKlarnaNotificationsApi>(client(NotificationsClient), refitSettings);
}
