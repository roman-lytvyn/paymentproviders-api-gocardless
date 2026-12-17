using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of creditors.</summary>
public class CreditorListResponse
{
    /// <summary>The list of creditors from the response.</summary>
    [JsonProperty("creditors")]
    public List<Creditor>? Creditors { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
