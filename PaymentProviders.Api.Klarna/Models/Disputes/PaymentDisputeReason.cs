namespace PaymentProviders.Api.Klarna.Models;

public static class PaymentDisputeReason
{
    public const string RefundNotProcessed = "REFUND_NOT_PROCESSED";

    public const string ProductsOrServicesNotReceived = "PRODUCTS_OR_SERVICES_NOT_RECEIVED";

    public const string ProductsDefectiveOrNotAsDescribed = "PRODUCTS_DEFECTIVE_OR_NOT_AS_DESCRIBED";

    public const string IncorrectAmount = "INCORRECT_AMOUNT";

    public const string PurchaseHighRisk = "PURCHASE_HIGH_RISK";

    public const string PurchaseUnauthorized = "PURCHASE_UNAUTHORIZED";

    public const string NonCompliance = "NON_COMPLIANCE";

    public const string NonGuaranteedPaymentProgram = "NON_GUARANTEED_PAYMENT_PROGRAM";
}
