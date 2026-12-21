using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaginationResponseLinks
{
    [JsonProperty("next")]
    public Link? Next { get; set; }

    [JsonProperty("prev")]
    public Link? Prev { get; set; }
}
