using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class AuthorizedPaymentMethod
{
    [JsonProperty("number_of_days")]
    public long? NumberOfDays { get; set; }

    [JsonProperty("number_of_installments")]
    public long? NumberOfInstallments { get; set; }

    /// <seealso cref="AuthorizedPaymentMethodType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
