namespace PaymentProviders.Api.Klarna.IntegrationTests;

/// <summary>Endpoints no test can call successfully with the account as it is set up, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "Needs an authorization token, which only the Klarna payment widget in a browser can create after a buyer approves the purchase.",
			"DELETE /payments/v1/authorizations/{authorizationToken}",
			"POST /payments/v1/authorizations/{authorizationToken}/order",
			"POST /payments/v1/authorizations/{authorizationToken}/customer-token");

		Add(reasons, "Needs an order, which exists only after a buyer approved a purchase in the Klarna payment widget.",
			"GET /ordermanagement/v1/orders/{orderId}",
			"POST /ordermanagement/v1/orders/{orderId}/acknowledge",
			"PATCH /ordermanagement/v1/orders/{orderId}/authorization",
			"PATCH /ordermanagement/v1/orders/{orderId}/customer-details",
			"POST /ordermanagement/v1/orders/{orderId}/extend-authorization-time",
			"PATCH /ordermanagement/v1/orders/{orderId}/merchant-references",
			"POST /ordermanagement/v1/orders/{orderId}/release-remaining-authorization",
			"POST /ordermanagement/v1/orders/{orderId}/shipping-info",
			"POST /ordermanagement/v1/orders/{orderId}/cancel");

		Add(reasons, "Needs a captured order, which exists only after a buyer approved a purchase in the Klarna payment widget.",
			"GET /ordermanagement/v1/orders/{orderId}/captures",
			"POST /ordermanagement/v1/orders/{orderId}/captures",
			"GET /ordermanagement/v1/orders/{orderId}/captures/{captureId}",
			"PATCH /ordermanagement/v1/orders/{orderId}/captures/{captureId}/extend-due-date",
			"GET /ordermanagement/v1/orders/{orderId}/captures/{captureId}/extend-due-date-options",
			"POST /ordermanagement/v1/orders/{orderId}/captures/{captureId}/shipping-info",
			"POST /ordermanagement/v1/orders/{orderId}/captures/{captureId}/trigger-send-out",
			"POST /ordermanagement/v1/orders/{orderId}/refunds",
			"GET /ordermanagement/v1/orders/{orderId}/refunds/{refundId}");

		Add(reasons, "Needs a customer token, which only a buyer can create by approving a tokenizing purchase in the Klarna payment widget.",
			"GET /customer-token/v1/tokens/{customerToken}",
			"POST /customer-token/v1/tokens/{customerToken}/order",
			"PATCH /customer-token/v1/tokens/{customerToken}/status");

		Add(reasons, "Needs a merchant account enrolled in Klarna disputes and a dispute, which a cardholder's bank raises and no call can create.",
			"POST /v4/payment/disputes/merchants/{merchantId}/enroll",
			"POST /v4/payment/disputes/partners/{partnerId}/enroll",
			"GET /v4/payment/disputes",
			"GET /v4/payment/disputes/{paymentDisputeId}",
			"POST /v4/payment/disputes/{paymentDisputeId}/accept-loss",
			"POST /v4/payment/disputes/{paymentDisputeId}/represent",
			"POST /v4/payment/disputes/{paymentDisputeId}/appeal",
			"GET /v4/payment/disputes/{paymentDisputeId}/attachments/{paymentDisputeAttachmentId}/download");

		Add(reasons, "Needs a buyer who opened the hosted page and approved the purchase, which no call can do.",
			"POST /hpp/v1/sessions/{sessionId}/distribution");

		Add(reasons, "Needs a merchant card account, which Klarna enables per merchant, and an order.",
			"POST /merchantcard/v3/promises",
			"GET /merchantcard/v3/promises/{promiseId}",
			"POST /merchantcard/v3/settlements",
			"GET /merchantcard/v3/orders/{orderId}/cancel-request",
			"POST /merchantcard/v3/orders/{orderId}/cancel-request");

		Add(reasons, "Needs a settled payout, which a playground account has none of.",
			"GET /settlements/v1/payouts/{paymentReference}",
			"GET /settlements/v1/reports/payout-with-transactions",
			"GET /settlements/v1/reports/payout",
			"GET /settlements/v1/reports/payouts-summary-with-transactions",
			"GET /settlements/v1/reports/payouts-summary");

		return reasons;
	}

	private static void Add(Dictionary<string, string> reasons, string reason, params string[] endpoints)
	{
		foreach (var endpoint in endpoints)
			reasons[endpoint] = reason;
	}
}
