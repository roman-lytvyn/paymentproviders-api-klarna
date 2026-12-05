using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Options
{
    [JsonProperty("color_border")]
    public string? ColorBorder { get; set; }

    [JsonProperty("color_border_selected")]
    public string? ColorBorderSelected { get; set; }

    [JsonProperty("color_details")]
    public string? ColorDetails { get; set; }

    [JsonProperty("color_text")]
    public string? ColorText { get; set; }

    [JsonProperty("radius_border")]
    public string? RadiusBorder { get; set; }
}
