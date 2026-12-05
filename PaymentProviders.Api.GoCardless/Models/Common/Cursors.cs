using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

public class Cursors
{
    [JsonProperty("after")]
    public string? After { get; set; }

    [JsonProperty("before")]
    public string? Before { get; set; }
}
