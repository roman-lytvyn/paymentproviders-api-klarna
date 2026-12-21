using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class TransactionCollection
{
    [JsonProperty("transactions")]
    public List<Transaction>? Transactions { get; set; }

    [JsonProperty("pagination")]
    public Pagination? Pagination { get; set; }
}
