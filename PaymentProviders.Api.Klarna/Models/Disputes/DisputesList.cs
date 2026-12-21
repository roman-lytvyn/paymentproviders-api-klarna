using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class DisputesList
{
    [JsonProperty("disputes")]
    public List<PaymentDisputeBody>? Disputes { get; set; }

    [JsonProperty("pagination")]
    public PaginationResponse? Pagination { get; set; }
}
