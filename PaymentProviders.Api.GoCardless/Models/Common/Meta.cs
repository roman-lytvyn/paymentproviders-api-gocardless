using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

public class Meta
{
    [JsonProperty("cursors")]
    public Cursors? Cursors { get; set; }

    [JsonProperty("limit")]
    public long? Limit { get; set; }
}
