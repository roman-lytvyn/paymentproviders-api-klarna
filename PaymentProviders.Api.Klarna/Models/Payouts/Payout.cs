using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Payout
{
    [JsonProperty("totals")]
    public Totals? Totals { get; set; }

    [JsonProperty("payment_reference")]
    public string? PaymentReference { get; set; }

    [JsonProperty("payout_date")]
    public string? PayoutDate { get; set; }

    [JsonProperty("currency_code")]
    public string? CurrencyCode { get; set; }

    [JsonProperty("currency_code_of_registration_country")]
    public string? CurrencyCodeOfRegistrationCountry { get; set; }

    /// <seealso cref="PayoutMerchantSettlementType"/>
    [JsonProperty("merchant_settlement_type")]
    public string? MerchantSettlementType { get; set; }

    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }

    [JsonProperty("transactions")]
    public string? Transactions { get; set; }
}
