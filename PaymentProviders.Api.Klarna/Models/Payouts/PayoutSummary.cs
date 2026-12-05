using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PayoutSummary
{
    [JsonProperty("summary_total_fee_correction_amount")]
    public long? SummaryTotalFeeCorrectionAmount { get; set; }

    [JsonProperty("summary_payout_date_start")]
    public string? SummaryPayoutDateStart { get; set; }

    [JsonProperty("summary_total_release_amount")]
    public long? SummaryTotalReleaseAmount { get; set; }

    [JsonProperty("summary_settlement_currency")]
    public string? SummarySettlementCurrency { get; set; }

    [JsonProperty("summary_payout_date_end")]
    public string? SummaryPayoutDateEnd { get; set; }

    [JsonProperty("summary_total_tax_amount")]
    public long? SummaryTotalTaxAmount { get; set; }

    [JsonProperty("summary_total_settlement_amount")]
    public long? SummaryTotalSettlementAmount { get; set; }

    [JsonProperty("summary_total_holdback_amount")]
    public long? SummaryTotalHoldbackAmount { get; set; }

    [JsonProperty("summary_total_reversal_amount")]
    public long? SummaryTotalReversalAmount { get; set; }

    [JsonProperty("summary_total_return_amount")]
    public long? SummaryTotalReturnAmount { get; set; }

    [JsonProperty("summary_total_fee_amount")]
    public long? SummaryTotalFeeAmount { get; set; }

    [JsonProperty("summary_total_commission_amount")]
    public long? SummaryTotalCommissionAmount { get; set; }

    [JsonProperty("summary_total_commission_reversal_amount")]
    public long? SummaryTotalCommissionReversalAmount { get; set; }

    [JsonProperty("summary_total_sale_amount")]
    public long? SummaryTotalSaleAmount { get; set; }

    [JsonProperty("summary_total_repay_amount")]
    public long? SummaryTotalRepayAmount { get; set; }
}
