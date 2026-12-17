using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

public class OutboundPaymentImportCreateRequest
{
    [JsonProperty("entry_items")]
    public List<OutboundPaymentImportCreateRequestEntryItemsItem>? EntryItems { get; set; }

    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public OutboundPaymentImportCreateRequestLinks? Links { get; set; }
}
