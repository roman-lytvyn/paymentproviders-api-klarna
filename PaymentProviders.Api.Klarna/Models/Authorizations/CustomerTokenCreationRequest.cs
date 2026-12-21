using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CustomerTokenCreationRequest
{
    [JsonProperty("billing_address")]
    public Address? BillingAddress { get; set; }

    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("intended_use")]
    public string? IntendedUse { get; set; }

    /// <seealso cref="KlarnaLocales"/>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <seealso cref="KlarnaCountries"/>
    [JsonProperty("purchase_country")]
    public string? PurchaseCountry { get; set; }

    /// <seealso cref="KlarnaCurrencies"/>
    [JsonProperty("purchase_currency")]
    public string? PurchaseCurrency { get; set; }
}
