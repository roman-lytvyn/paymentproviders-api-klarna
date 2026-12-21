namespace PaymentProviders.Api.Klarna.IntegrationTests;

public class ApiTests : TestsBase
{
	[Test]
	public async Task Session_IsCreatedReadAndUpdated()
	{
		var created = Ok(await Api.Sessions.CreateAsync(NewSession()));
		Assert.That(created.SessionId, Is.Not.Null.And.Not.Empty);
		Assert.That(created.ClientToken, Is.Not.Null.And.Not.Empty);

		var read = Ok(await Api.Sessions.GetAsync(created.SessionId!));
		Assert.That(read.PurchaseCountry, Is.EqualTo("SE").IgnoreCase);
		Assert.That(read.Status, Is.EqualTo(SessionReadStatus.Incomplete));

		var update = NewSession();
		update.MerchantReference2 = Unique("update");
		Ok(await Api.Sessions.UpdateAsync(created.SessionId!, new Session
		{
			PurchaseCountry = update.PurchaseCountry,
			PurchaseCurrency = update.PurchaseCurrency,
			Locale = update.Locale,
			OrderAmount = update.OrderAmount,
			OrderTaxAmount = update.OrderTaxAmount,
			OrderLines = update.OrderLines,
			MerchantReference2 = update.MerchantReference2
		}));

		Assert.That(Ok(await Api.Sessions.GetAsync(created.SessionId!)).MerchantReference2, Is.EqualTo(update.MerchantReference2));
	}

	[Test]
	public async Task HostedPaymentPage_IsCreatedReadAndDisabled()
	{
		var session = Ok(await Api.Sessions.CreateAsync(NewSession()));

		var page = Ok(await Api.HostedPaymentPages.CreateAsync(new SessionCreationRequestV1
		{
			PaymentSessionUrl = $"https://api.playground.klarna.com/payments/v1/sessions/{session.SessionId}",
			MerchantUrls = new MerchantUrlsV1
			{
				Success = "https://example.com/success?token={{authorization_token}}",
				Cancel = "https://example.com/cancel",
				Back = "https://example.com/back",
				Failure = "https://example.com/failure",
				Error = "https://example.com/error"
			}
		}));
		Assert.That(page.SessionId, Is.Not.Null.And.Not.Empty);
		Assert.That(page.RedirectUrl, Is.Not.Null.And.Not.Empty);

		var read = Ok(await Api.HostedPaymentPages.GetAsync(page.SessionId!));
		Assert.That(read.Status, Is.EqualTo(SessionResponseV1Status.Waiting));

		Ok(await Api.HostedPaymentPages.DisableAsync(page.SessionId!));
	}

	[Test]
	public async Task Payouts_AreListedAndSummarised()
	{
		var list = Ok(await Api.Payouts.ListAsync(new PayoutsListOptions { Size = 5 }));
		Assert.That(list.Payouts, Is.Not.Null);

		var from = DateTime.UtcNow.AddDays(-30).ToString("yyyy-MM-dd'T'00:00:00'Z'");
		var to = DateTime.UtcNow.ToString("yyyy-MM-dd'T'00:00:00'Z'");
		Ok(await Api.Payouts.GetSummaryAsync(from, to));
	}

	[Test]
	public async Task Transactions_AreListed()
	{
		var list = Ok(await Api.Transactions.ListAsync(new TransactionsListOptions { Size = 5 }));

		Assert.That(list.Transactions, Is.Not.Null);
	}

	[Test]
	public async Task UnknownOrder_IsRefused()
	{
		Refused(await Api.Orders.GetAsync("00000000-0000-0000-0000-000000000000"));
	}

	[Test]
	public async Task UnknownSession_IsRefused()
	{
		Refused(await Api.Sessions.GetAsync("00000000-0000-0000-0000-000000000000"));
	}

	[Test]
	public async Task WrongKey_IsRefused()
	{
		_ = Api;
		var client = new KlarnaApiClient(new KlarnaApiSettings { ApiKey = "wrong", Username = "wrong" }, innerHandler: new EndpointRecorder());

		var response = await client.Sessions.CreateAsync(NewSession());

		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
	}

	[Test]
	public async Task Disputes_AreListed()
	{
		var list = Ok(await Api.Disputes.ListAsync(new DisputesListOptions { Size = 5 }));

		Assert.That(list.Disputes, Is.Not.Null);
	}

	[Test]
	public async Task PayoutsSummaryReport_IsDownloadedAsCsv()
	{
		var from = DateTime.UtcNow.AddDays(-30).ToString("yyyy-MM-dd'T'00:00:00'Z'");
		var to = DateTime.UtcNow.ToString("yyyy-MM-dd'T'00:00:00'Z'");

		var report = Ok(await Api.Payouts.GetSummaryReportCsvAsync(from, to));

		Assert.That(report, Is.Not.Empty);
	}

	[Test]
	public async Task PayoutsSummaryReport_IsRefusedAsPdfWithoutPayouts()
	{
		var from = DateTime.UtcNow.AddDays(-30).ToString("yyyy-MM-dd'T'00:00:00'Z'");
		var to = DateTime.UtcNow.ToString("yyyy-MM-dd'T'00:00:00'Z'");

		Refused(await Api.Payouts.GetSummaryReportPdfAsync(from, to));
	}
}