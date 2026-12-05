using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CustomerV1
{
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    [JsonProperty("family_name")]
    public string? FamilyName { get; set; }

    [JsonProperty("given_name")]
    public string? GivenName { get; set; }

    [JsonProperty("national_identification_number")]
    public string? NationalIdentificationNumber { get; set; }

    [JsonProperty("title")]
    public string? Title { get; set; }
}
