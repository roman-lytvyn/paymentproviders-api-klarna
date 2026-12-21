namespace PaymentProviders.Api.Klarna.Models;

public static class TransactionType
{
    public const string Commission = "COMMISSION";

    public const string Sale = "SALE";

    public const string Reversal = "REVERSAL";

    public const string Return = "RETURN";

    public const string Tax = "TAX";

    public const string Fee = "FEE";

    public const string FeeRefund = "FEE_REFUND";

    public const string Correction = "CORRECTION";

    public const string ReversalMerchantProtection = "REVERSAL_MERCHANT_PROTECTION";

    public const string Charge = "CHARGE";

    public const string Credit = "CREDIT";

    public const string Holdback = "HOLDBACK";

    public const string Release = "RELEASE";
}
