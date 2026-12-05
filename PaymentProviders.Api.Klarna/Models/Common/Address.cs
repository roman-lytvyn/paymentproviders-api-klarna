using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Address
{
    [JsonProperty("attention")]
    public string? Attention { get; set; }

    [JsonProperty("city")]
    public string? City { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("family_name")]
    public string? FamilyName { get; set; }

    [JsonProperty("given_name")]
    public string? GivenName { get; set; }

    [JsonProperty("organization_name")]
    public string? OrganizationName { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    [JsonProperty("region")]
    public string? Region { get; set; }

    [JsonProperty("street_address")]
    public string? StreetAddress { get; set; }

    [JsonProperty("street_address2")]
    public string? StreetAddress2 { get; set; }

    [JsonProperty("title")]
    public string? Title { get; set; }
}
