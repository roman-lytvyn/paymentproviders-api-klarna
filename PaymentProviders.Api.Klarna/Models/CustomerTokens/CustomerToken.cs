using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CustomerToken
{
    [JsonProperty("card")]
    public CardInformation? Card { get; set; }

    [JsonProperty("direct_debit")]
    public DirectDebitInformation? DirectDebit { get; set; }

    [JsonProperty("payment_method_type")]
    public string? PaymentMethodType { get; set; }

    /// <seealso cref="CustomerTokenStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
