using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CustomerRead
{
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    [JsonProperty("gender")]
    public string? Gender { get; set; }

    /// <seealso cref="CustomerReadOrganizationEntityType"/>
    [JsonProperty("organization_entity_type")]
    public string? OrganizationEntityType { get; set; }

    [JsonProperty("organization_registration_id")]
    public string? OrganizationRegistrationId { get; set; }

    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("vat_id")]
    public string? VatId { get; set; }
}
