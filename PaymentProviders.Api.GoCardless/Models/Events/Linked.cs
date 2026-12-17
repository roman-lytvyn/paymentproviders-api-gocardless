using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

public class Linked
{
    [JsonProperty("billing_requests")]
    public List<BillingRequest>? BillingRequests { get; set; }

    [JsonProperty("creditors")]
    public List<Creditor>? Creditors { get; set; }

    [JsonProperty("customers")]
    public List<Customer>? Customers { get; set; }

    [JsonProperty("instalment_schedules")]
    public List<InstalmentSchedule>? InstalmentSchedules { get; set; }

    [JsonProperty("mandates")]
    public List<Mandate>? Mandates { get; set; }

    [JsonProperty("outbound_payments")]
    public List<OutboundPayment>? OutboundPayments { get; set; }

    [JsonProperty("payer_authorisations")]
    public List<PayerAuthorisation>? PayerAuthorisations { get; set; }

    [JsonProperty("payment_account_transactions")]
    public List<PaymentAccountTransaction>? PaymentAccountTransactions { get; set; }

    [JsonProperty("payments")]
    public List<Payment>? Payments { get; set; }

    [JsonProperty("payouts")]
    public List<Payout>? Payouts { get; set; }

    [JsonProperty("refunds")]
    public List<Refund>? Refunds { get; set; }

    [JsonProperty("scheme_identifiers")]
    public List<SchemeIdentifier>? SchemeIdentifiers { get; set; }

    [JsonProperty("subscriptions")]
    public List<Subscription>? Subscriptions { get; set; }
}
