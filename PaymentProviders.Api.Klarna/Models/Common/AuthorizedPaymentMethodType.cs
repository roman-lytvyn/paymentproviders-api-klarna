namespace PaymentProviders.Api.Klarna.Models;

public static class AuthorizedPaymentMethodType
{
    public const string Invoice = "invoice";

    public const string FixedAmount = "fixed_amount";

    public const string BaseAccount = "base_account";

    public const string DirectDebit = "direct_debit";

    public const string DirectBankTransfer = "direct_bank_transfer";

    public const string B2bInvoice = "b2b_invoice";

    public const string Card = "card";

    public const string SliceItByCard = "slice_it_by_card";

    public const string PayLaterByCard = "pay_later_by_card";

    public const string PayByCard = "pay_by_card";

    public const string FixedSumCredit = "fixed_sum_credit";

    public const string AlternativePaymentMethod = "alternative_payment_method";

    public const string Pix = "pix";

    public const string DeferredInterest = "deferred_interest";
}
