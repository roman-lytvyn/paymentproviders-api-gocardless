using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>Events.ListAsync</c>.</summary>
public class EventsListOptions
{
    /// <summary>Limit to events with a given <c>action</c>.</summary>
    public string? Action { get; set; }

    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>ID of a billing request. If specified, this endpoint will return all events for the given billing request.</summary>
    public string? BillingRequest { get; set; }

    /// <summary>Limit to records created within certain times.</summary>
    public IDictionary<string, string>? CreatedAt { get; set; }

    /// <summary>ID of an creditor. If specified, this endpoint will return all events for the given creditor.</summary>
    public string? Creditor { get; set; }

    /// <summary>ID of an export. If specified, this endpoint will return all events for the given export.</summary>
    public string? Export { get; set; }

    /// <summary>Includes linked resources in the response. Must be used with the <c>resource_type</c> parameter specified.</summary>
    /// <seealso cref="EventsListInclude"/>
    public string? Include { get; set; }

    /// <summary>ID of an instalment schedule. If specified, this endpoint will return all events for the given instalment schedule.</summary>
    public string? InstalmentSchedule { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>ID of a mandate. If specified, this endpoint will return all events for the given mandate.</summary>
    public string? Mandate { get; set; }

    /// <summary>ID of an outbound_payment. If specified, this endpoint will return all events for the given payment.</summary>
    public string? OutboundPayment { get; set; }

    /// <summary>ID of an event. If specified, this endpoint will return all events whose parent_event is the given event ID.</summary>
    public string? ParentEvent { get; set; }

    /// <summary>ID of a payer authorisation.</summary>
    public string? PayerAuthorisation { get; set; }

    /// <summary>ID of a payment. If specified, this endpoint will return all events for the given payment.</summary>
    public string? Payment { get; set; }

    /// <summary>ID of a payment account transaction. If specified, this endpoint will return all events for the given transaction.</summary>
    public string? PaymentAccountTransaction { get; set; }

    /// <summary>ID of a payout. If specified, this endpoint will return all events for the given payout.</summary>
    public string? Payout { get; set; }

    /// <summary>ID of a refund. If specified, this endpoint will return all events for the given refund.</summary>
    public string? Refund { get; set; }

    /// <summary>Type of resource that you'd like to get all events for. Cannot be used together with the <c>billing_request</c>, <c>creditor</c>, <c>export</c>,<c>instalment_schedule</c>, <c>mandate</c>, <c>payer_authorisation</c>, <c>payment</c>, <c>payout</c>, <c>refund</c>, <c>scheme_identifier</c>, <c>subscription</c>, <c>outbound_payment</c> or <c>payment_account_transaction</c> parameters.</summary>
    /// <seealso cref="EventsListResourceType"/>
    public string? ResourceType { get; set; }

    /// <summary>ID of a scheme identifier. If specified, this endpoint will return all events for the given scheme identifier.</summary>
    public string? SchemeIdentifier { get; set; }

    /// <summary>ID of a subscription. If specified, this endpoint will return all events for the given subscription.</summary>
    public string? Subscription { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("action", Action)
            .Add("after", After)
            .Add("before", Before)
            .Add("billing_request", BillingRequest)
            .AddDeep("created_at", CreatedAt)
            .Add("creditor", Creditor)
            .Add("export", Export)
            .Add("include", Include)
            .Add("instalment_schedule", InstalmentSchedule)
            .Add("limit", Limit)
            .Add("mandate", Mandate)
            .Add("outbound_payment", OutboundPayment)
            .Add("parent_event", ParentEvent)
            .Add("payer_authorisation", PayerAuthorisation)
            .Add("payment", Payment)
            .Add("payment_account_transaction", PaymentAccountTransaction)
            .Add("payout", Payout)
            .Add("refund", Refund)
            .Add("resource_type", ResourceType)
            .Add("scheme_identifier", SchemeIdentifier)
            .Add("subscription", Subscription)
            .Values;
}
