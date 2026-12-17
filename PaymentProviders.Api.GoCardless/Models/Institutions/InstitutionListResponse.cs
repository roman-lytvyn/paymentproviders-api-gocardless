using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of institutions.</summary>
public class InstitutionListResponse
{
    /// <summary>The list of institutions from the response.</summary>
    [JsonProperty("institutions")]
    public List<Institution>? Institutions { get; set; }
}
