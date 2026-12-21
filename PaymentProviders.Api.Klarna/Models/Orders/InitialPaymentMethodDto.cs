using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class InitialPaymentMethodDto
{
    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("number_of_installments")]
    public long? NumberOfInstallments { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
