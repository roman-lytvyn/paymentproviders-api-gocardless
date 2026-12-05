using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a payout item resource.</summary>
public class PayoutItem
{
    /// <summary>The positive (credit) or negative (debit) value of the item, in fractional currency; the lowest denomination for the currency (e.g. pence in GBP, cents in EUR), to one decimal place.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Resources linked to this PayoutItem.</summary>
    [JsonProperty("links")]
    public PayoutItemLinks? Links { get; set; }

    /// <summary>An array of tax items beta</summary>
    [JsonProperty("taxes")]
    public List<PayoutItemTaxis>? Taxes { get; set; }

    /// <summary>The type of the credit (positive) or debit (negative) item in the payout (inclusive of VAT if applicable). One of:</summary>
    /// <seealso cref="PayoutItemType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
