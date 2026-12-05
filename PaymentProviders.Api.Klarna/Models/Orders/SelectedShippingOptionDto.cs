using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class SelectedShippingOptionDto
{
    [JsonProperty("carrier")]
    public string? Carrier { get; set; }

    [JsonProperty("carrier_product")]
    public CarrierProduct? CarrierProduct { get; set; }

    [JsonProperty("class")]
    public string? Class { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("location")]
    public Location? Location { get; set; }

    [JsonProperty("method")]
    public string? Method { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("price")]
    public long? Price { get; set; }

    [JsonProperty("selected_addons")]
    public List<Addon>? SelectedAddons { get; set; }

    [JsonProperty("tax_amount")]
    public long? TaxAmount { get; set; }

    [JsonProperty("tax_rate")]
    public long? TaxRate { get; set; }

    [JsonProperty("timeslot")]
    public Timeslot? Timeslot { get; set; }

    [JsonProperty("tms_reference")]
    public string? TmsReference { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
