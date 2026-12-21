namespace PaymentProviders.Api.Klarna.Models;

public static class TransactionDetailedType
{
    public const string Commission = "COMMISSION";

    public const string CreditedCorrection = "CREDITED_CORRECTION";

    public const string PurchaseFeePercentage = "PURCHASE_FEE_PERCENTAGE";

    public const string PurchaseFeePercentageRefund = "PURCHASE_FEE_PERCENTAGE_REFUND";

    public const string LateReturnFee = "LATE_RETURN_FEE";

    public const string PurchaseFeeFixed = "PURCHASE_FEE_FIXED";

    public const string ExpiryFeeGross = "EXPIRY_FEE_GROSS";

    public const string ExpiryFee = "EXPIRY_FEE";

    public const string ServicingFee = "SERVICING_FEE";

    public const string ReturnFee = "RETURN_FEE";

    public const string ExtraInvoiceFee = "EXTRA_INVOICE_FEE";

    public const string PurchaseReturn = "PURCHASE_RETURN";

    public const string CommissionReturn = "COMMISSION_RETURN";

    public const string Reversal = "REVERSAL";

    public const string FraudPolicyCharge = "FRAUD_POLICY_CHARGE";

    public const string CommissionReturnGross = "COMMISSION_RETURN_GROSS";

    public const string FraudPolicyCreditNet = "FRAUD_POLICY_CREDIT_NET";

    public const string Purchase = "PURCHASE";

    public const string ManualEntry = "MANUAL_ENTRY";

    public const string LoanPayout = "LOAN_PAYOUT";

    public const string LoanAmortisation = "LOAN_AMORTISATION";

    public const string LoanFee = "LOAN_FEE";

    public const string FeeRefund = "FEE_REFUND";

    public const string PurchaseCommissionPercentage = "PURCHASE_COMMISSION_PERCENTAGE";

    public const string RevenueShare = "REVENUE_SHARE";

    public const string RevenueShareReversal = "REVENUE_SHARE_REVERSAL";

    public const string ExtendDueDateFee = "EXTEND_DUE_DATE_FEE";

    public const string TransferFromLegacyIntegration = "TRANSFER_FROM_LEGACY_INTEGRATION";

    public const string FixedFeeCorrectionUk = "FIXED_FEE_CORRECTION_UK";

    public const string PercentageFeeCorrectionUk = "PERCENTAGE_FEE_CORRECTION_UK";

    public const string VatOnFeeCorrectionUk = "VAT_ON_FEE_CORRECTION_UK";

    public const string FixedFeeCorrectionSe = "FIXED_FEE_CORRECTION_SE";

    public const string PercentageFeeCorrectionSe = "PERCENTAGE_FEE_CORRECTION_SE";

    public const string PercentageFeeCorrection = "PERCENTAGE_FEE_CORRECTION";

    public const string FixedFeeCorrection = "FIXED_FEE_CORRECTION";

    public const string RollingReserve = "ROLLING_RESERVE";

    public const string PercentageFees = "PERCENTAGE_FEES";

    public const string PaymentReminder = "PAYMENT_REMINDER";

    public const string Correction = "CORRECTION";

    public const string UnderReview = "UNDER_REVIEW";

    public const string InsufficientBankAccountDetails = "INSUFFICIENT_BANK_ACCOUNT_DETAILS";

    public const string DisputeFee = "DISPUTE_FEE";

    public const string DisputeFeeRefund = "DISPUTE_FEE_REFUND";

    public const string CorrectionDispute = "CORRECTION_DISPUTE";

    public const string PaymentDefault = "PAYMENT_DEFAULT";
}
