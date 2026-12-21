namespace PaymentProviders.Api.Klarna.IntegrationTests;

/// <summary>
/// Calls that need a resource the playground account cannot create (an authorization token, an order, a customer
/// token, a dispute, a payout, a merchant card). Each is sent with an identifier that does not exist, and Klarna must
/// answer with an error of the 4xx kind that the client reads into <see cref="KlarnaError"/>.
/// </summary>
public class RefusedCallsTests : TestsBase
{
	private const string Unknown = "00000000-0000-0000-0000-000000000000";

	private static readonly UpdateShippingInfo Shipping = new();

	private static IEnumerable<TestCaseData> Calls()
	{
		static TestCaseData Case(string name, Func<KlarnaApiClient, Task<KlarnaResponse>> call) => new TestCaseData(call).SetName(name);

		yield return Case("Authorizations_Cancel", async api => await api.Authorizations.CancelAsync(Unknown));
		yield return Case("Authorizations_CreateOrder", async api => await api.Authorizations.CreateOrderAsync(Unknown, new CreateOrderRequest { PurchaseCountry = "SE", PurchaseCurrency = "SEK", OrderAmount = 100, OrderLines = new List<OrderLine> { new() { Name = "a", Quantity = 1, UnitPrice = 100, TotalAmount = 100 } } }));
		yield return Case("Authorizations_CreateCustomerToken", async api => await api.Authorizations.CreateCustomerTokenAsync(Unknown, new CustomerTokenCreationRequest()));

		yield return Case("CustomerTokens_Get", async api => await api.CustomerTokens.GetAsync(Unknown));
		yield return Case("CustomerTokens_CreateOrder", async api => await api.CustomerTokens.CreateOrderAsync(Unknown, new CustomerTokenOrder()));
		yield return Case("CustomerTokens_UpdateStatus", async api => await api.CustomerTokens.UpdateStatusAsync(Unknown, new CustomerTokenStatusUpdateRequest()));

		yield return Case("Orders_Acknowledge", async api => await api.Orders.AcknowledgeAsync(Unknown));
		yield return Case("Orders_UpdateAuthorization", async api => await api.Orders.UpdateAuthorizationAsync(Unknown, new UpdateAuthorization()));
		yield return Case("Orders_UpdateCustomerDetails", async api => await api.Orders.UpdateCustomerDetailsAsync(Unknown, new UpdateConsumer()));
		yield return Case("Orders_ExtendAuthorizationTime", async api => await api.Orders.ExtendAuthorizationTimeAsync(Unknown));
		yield return Case("Orders_UpdateMerchantReferences", async api => await api.Orders.UpdateMerchantReferencesAsync(Unknown, new UpdateMerchantReferences()));
		yield return Case("Orders_ReleaseRemainingAuthorization", async api => await api.Orders.ReleaseRemainingAuthorizationAsync(Unknown));
		yield return Case("Orders_AddShippingInfo", async api => await api.Orders.AddShippingInfoAsync(Unknown, Shipping));
		yield return Case("Orders_Cancel", async api => await api.Orders.CancelAsync(Unknown));

		yield return Case("Captures_List", async api => await api.Captures.ListAsync(Unknown));
		yield return Case("Captures_Create", async api => await api.Captures.CreateAsync(Unknown, new CaptureObject { CapturedAmount = 100 }));
		yield return Case("Captures_Get", async api => await api.Captures.GetAsync(Unknown, Unknown));
		yield return Case("Captures_ExtendDueDate", async api => await api.Captures.ExtendDueDateAsync(Unknown, Unknown, new ExtendDueDateRequest()));
		yield return Case("Captures_GetDueDateOptions", async api => await api.Captures.GetDueDateOptionsAsync(Unknown, Unknown));
		yield return Case("Captures_AddShippingInfo", async api => await api.Captures.AddShippingInfoAsync(Unknown, Unknown, Shipping));
		yield return Case("Captures_TriggerSendOut", async api => await api.Captures.TriggerSendOutAsync(Unknown, Unknown));
		yield return Case("Refunds_Create", async api => await api.Refunds.CreateAsync(Unknown, new RefundObject { RefundedAmount = 100 }));
		yield return Case("Refunds_Get", async api => await api.Refunds.GetAsync(Unknown, Unknown));

		yield return Case("Disputes_EnrollMerchant", async api => await api.Disputes.EnrollMerchantAsync("merchant-1"));
		yield return Case("Disputes_EnrollPartner", async api => await api.Disputes.EnrollPartnerAsync("partner-1", new SelfOnboardPartnerRequestPayload()));
		yield return Case("Disputes_Get", async api => await api.Disputes.GetAsync(Unknown));
		yield return Case("Disputes_AcceptLoss", async api => await api.Disputes.AcceptLossAsync(Unknown));
		yield return Case("Disputes_Respond", async api => await api.Disputes.RespondAsync(Unknown, new PaymentDisputeRespondToEvidenceRequestPayload()));
		yield return Case("Disputes_Appeal", async api => await api.Disputes.AppealAsync(Unknown, new DisputesAppealRequest()));
		yield return Case("Disputes_GetAttachment", async api => await api.Disputes.GetAttachmentAsync(Unknown, Unknown));
		yield return Case("Disputes_UploadAttachment", async api => await api.Disputes.UploadAttachmentAsync(Unknown, new KlarnaFile(new MemoryStream(new byte[] { 1, 2, 3 }), "proof.pdf")));

		yield return Case("HostedPaymentPages_Distribute", async api => await api.HostedPaymentPages.DistributeAsync(Unknown, new DistributionRequestV1()));

		yield return Case("MerchantCards_CreatePromise", async api => await api.MerchantCards.CreatePromiseAsync(new PromiseRequest()));
		yield return Case("MerchantCards_GetPromise", async api => await api.MerchantCards.GetPromiseAsync(Unknown));
		yield return Case("MerchantCards_SettlePromise", async api => await api.MerchantCards.SettlePromiseAsync(new SettlementRequest()));
		yield return Case("MerchantCards_GetSettlement", async api => await api.MerchantCards.GetSettlementAsync(Unknown, "key-1"));
		yield return Case("MerchantCards_GetSettlementByOrder", async api => await api.MerchantCards.GetSettlementByOrderAsync(Unknown, "key-1"));
		yield return Case("MerchantCards_GetCancellation", async api => await api.MerchantCards.GetCancellationAsync(Unknown));
		yield return Case("MerchantCards_RequestCancellation", async api => await api.MerchantCards.RequestCancellationAsync(Unknown));

		yield return Case("Payouts_Get", async api => await api.Payouts.GetAsync(Unknown));
		yield return Case("Payouts_GetReportCsv", async api => await api.Payouts.GetReportCsvAsync(Unknown));
		yield return Case("Payouts_GetReportPdf", async api => await api.Payouts.GetReportPdfAsync(Unknown));
	}

	[TestCaseSource(nameof(Calls))]
	public async Task UnknownResource_IsRefused(Func<KlarnaApiClient, Task<KlarnaResponse>> call)
	{
		Refused(await call(Api));
	}
}
