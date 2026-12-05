using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class ExtendDueDateOptions
{
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("options")]
    public List<OptionDto>? Options { get; set; }
}
