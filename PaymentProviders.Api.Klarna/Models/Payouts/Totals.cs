using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Totals
{
    [JsonProperty("commission_amount")]
    public long? CommissionAmount { get; set; }

    [JsonProperty("commission_reversal_amount")]
    public long? CommissionReversalAmount { get; set; }

    [JsonProperty("repay_amount")]
    public long? RepayAmount { get; set; }

    [JsonProperty("sale_amount")]
    public long? SaleAmount { get; set; }

    [JsonProperty("holdback_amount")]
    public long? HoldbackAmount { get; set; }

    [JsonProperty("tax_amount")]
    public long? TaxAmount { get; set; }

    [JsonProperty("settlement_amount")]
    public long? SettlementAmount { get; set; }

    [JsonProperty("fee_correction_amount")]
    public long? FeeCorrectionAmount { get; set; }

    [JsonProperty("reversal_amount")]
    public long? ReversalAmount { get; set; }

    [JsonProperty("release_amount")]
    public long? ReleaseAmount { get; set; }

    [JsonProperty("return_amount")]
    public long? ReturnAmount { get; set; }

    [JsonProperty("fee_amount")]
    public long? FeeAmount { get; set; }

    [JsonProperty("charge_amount")]
    public long? ChargeAmount { get; set; }

    [JsonProperty("credit_amount")]
    public long? CreditAmount { get; set; }

    [JsonProperty("fee_refund_amount")]
    public long? FeeRefundAmount { get; set; }

    [JsonProperty("tax_refund_amount")]
    public long? TaxRefundAmount { get; set; }

    [JsonProperty("deposit_amount")]
    public long? DepositAmount { get; set; }

    [JsonProperty("opening_debt_balance_amount")]
    public long? OpeningDebtBalanceAmount { get; set; }

    [JsonProperty("closing_debt_balance_amount")]
    public long? ClosingDebtBalanceAmount { get; set; }
}
