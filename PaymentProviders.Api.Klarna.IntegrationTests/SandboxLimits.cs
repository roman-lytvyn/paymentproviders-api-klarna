namespace PaymentProviders.Api.Klarna.IntegrationTests;

/// <summary>Endpoints no test can call successfully with the account as it is set up, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "Klarna answers 404 for any authorization token that was not issued by the Klarna payment widget in a browser after a buyer approved the purchase, and no call can issue one.",
			"DELETE /payments/v1/authorizations/{authorizationToken}",
			"POST /payments/v1/authorizations/{authorizationToken}/order",
			"POST /payments/v1/authorizations/{authorizationToken}/customer-token");

		Add(reasons, "Klarna answers 404 NO_SUCH_ORDER (422 for updates): the account has no order, and an order is created only from an authorization token that a buyer approved in the Klarna payment widget.",
			"GET /ordermanagement/v1/orders/{orderId}",
			"POST /ordermanagement/v1/orders/{orderId}/acknowledge",
			"PATCH /ordermanagement/v1/orders/{orderId}/authorization",
			"PATCH /ordermanagement/v1/orders/{orderId}/customer-details",
			"POST /ordermanagement/v1/orders/{orderId}/extend-authorization-time",
			"PATCH /ordermanagement/v1/orders/{orderId}/merchant-references",
			"POST /ordermanagement/v1/orders/{orderId}/release-remaining-authorization",
			"POST /ordermanagement/v1/orders/{orderId}/shipping-info",
			"POST /ordermanagement/v1/orders/{orderId}/cancel");

		Add(reasons, "Klarna answers 404 or 422 for an order that does not exist: the account has no order to capture or refund, and an order is created only from an authorization token that a buyer approved in the Klarna payment widget.",
			"GET /ordermanagement/v1/orders/{orderId}/captures",
			"POST /ordermanagement/v1/orders/{orderId}/captures",
			"GET /ordermanagement/v1/orders/{orderId}/captures/{captureId}",
			"PATCH /ordermanagement/v1/orders/{orderId}/captures/{captureId}/extend-due-date",
			"GET /ordermanagement/v1/orders/{orderId}/captures/{captureId}/extend-due-date-options",
			"POST /ordermanagement/v1/orders/{orderId}/captures/{captureId}/shipping-info",
			"POST /ordermanagement/v1/orders/{orderId}/captures/{captureId}/trigger-send-out",
			"POST /ordermanagement/v1/orders/{orderId}/refunds",
			"GET /ordermanagement/v1/orders/{orderId}/refunds/{refundId}");

		Add(reasons, "Klarna answers 404 TOKEN_NOT_FOUND (400 for updates): the account has no customer token, and one is created only when a buyer approves a tokenizing purchase in the Klarna payment widget.",
			"GET /customer-token/v1/tokens/{customerToken}",
			"POST /customer-token/v1/tokens/{customerToken}/order",
			"PATCH /customer-token/v1/tokens/{customerToken}/status");

		Add(reasons, "Klarna answers 403 OPERATION_FORBIDDEN (insufficient privileges) to enrolling, and 400 for a dispute that does not exist: the account is not enrolled and has no dispute, which a cardholder's bank raises and no call can create.",
			"POST /v4/payment/disputes/merchants/{merchantId}/enroll",
			"POST /v4/payment/disputes/partners/{partnerId}/enroll",
			"GET /v4/payment/disputes/{paymentDisputeId}",
			"POST /v4/payment/disputes/{paymentDisputeId}/accept-loss",
			"POST /v4/payment/disputes/{paymentDisputeId}/represent",
			"POST /v4/payment/disputes/{paymentDisputeId}/appeal",
			"POST /v4/payment/disputes/{paymentDisputeId}/attachments",
			"GET /v4/payment/disputes/{paymentDisputeId}/attachments/{paymentDisputeAttachmentId}/download");

		Add(reasons, "Klarna answers 400 until a buyer opened the hosted page and approved the purchase, which no call can do.",
			"POST /hpp/v1/sessions/{sessionId}/distribution");

		Add(reasons, "Klarna answers 403 INVALID_OPERATION (merchant is not VCN enabled): Klarna enables merchant cards per merchant account.",
			"POST /merchantcard/v3/promises",
			"GET /merchantcard/v3/promises/{promiseId}",
			"POST /merchantcard/v3/settlements",
			"GET /merchantcard/v3/settlements/{settlementId}",
			"GET /merchantcard/v3/settlements/order/{orderId}",
			"GET /merchantcard/v3/orders/{orderId}/cancel-request",
			"POST /merchantcard/v3/orders/{orderId}/cancel-request");

		Add(reasons, "Klarna answers 404 RESOURCE_NOT_FOUND: the playground account has no settled payout.",
			"GET /settlements/v1/payouts/{paymentReference}",
			"GET /settlements/v1/reports/payout-with-transactions",
			"GET /settlements/v1/reports/payout",
			"GET /settlements/v1/reports/payouts-summary");

		return reasons;
	}

	private static void Add(Dictionary<string, string> reasons, string reason, params string[] endpoints)
	{
		foreach (var endpoint in endpoints)
			reasons[endpoint] = reason;
	}
}
