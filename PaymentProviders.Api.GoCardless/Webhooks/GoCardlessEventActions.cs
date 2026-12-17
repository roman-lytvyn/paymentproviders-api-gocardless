namespace PaymentProviders.Api.GoCardless.Webhooks;

/// <summary>
/// The values of <see cref="Models.GoCardlessEvent.Action"/> that GoCardless documents. An action belongs to the
/// resource type of the event, see <see cref="Models.GoCardlessEventResourceType"/>; the same word can occur for several
/// resource types.
/// </summary>
public static class GoCardlessEventActions
{
	/// <summary>The resource was created.</summary>
	public const string Created = "created";

	/// <summary>The customer approved the mandate, payment or subscription.</summary>
	public const string CustomerApprovalGranted = "customer_approval_granted";

	/// <summary>The customer rejected the mandate, payment or subscription.</summary>
	public const string CustomerApprovalDenied = "customer_approval_denied";

	/// <summary>The approval of the customer was not needed.</summary>
	public const string CustomerApprovalSkipped = "customer_approval_skipped";

	/// <summary>The mandate or payment was sent to the bank.</summary>
	public const string Submitted = "submitted";

	/// <summary>The mandate is active.</summary>
	public const string Active = "active";

	/// <summary>The resource was cancelled.</summary>
	public const string Cancelled = "cancelled";

	/// <summary>The resource failed.</summary>
	public const string Failed = "failed";

	/// <summary>The mandate was transferred to another bank account.</summary>
	public const string Transferred = "transferred";

	/// <summary>The mandate expired.</summary>
	public const string Expired = "expired";

	/// <summary>The mandate was reinstated.</summary>
	public const string Reinstated = "reinstated";

	/// <summary>The mandate was replaced by another one.</summary>
	public const string Replaced = "replaced";

	/// <summary>The mandate was used up.</summary>
	public const string Consumed = "consumed";

	/// <summary>The mandate was blocked.</summary>
	public const string Blocked = "blocked";

	/// <summary>The mandate was unblocked.</summary>
	public const string Unblocked = "unblocked";

	/// <summary>The mandate or payment must be sent to the bank again.</summary>
	public const string ResubmissionRequested = "resubmission_requested";

	/// <summary>The payment was confirmed by the bank.</summary>
	public const string Confirmed = "confirmed";

	/// <summary>The payment was included in a payout.</summary>
	public const string PaidOut = "paid_out";

	/// <summary>The payment was charged back.</summary>
	public const string ChargedBack = "charged_back";

	/// <summary>The chargeback of the payment was cancelled.</summary>
	public const string ChargebackCancelled = "chargeback_cancelled";

	/// <summary>The chargeback of the payment was settled.</summary>
	public const string ChargebackSettled = "chargeback_settled";

	/// <summary>The payment failed after it was confirmed, and the failure was settled.</summary>
	public const string LateFailureSettled = "late_failure_settled";

	/// <summary>A payout or refund was paid.</summary>
	public const string Paid = "paid";

	/// <summary>The refund was settled.</summary>
	public const string RefundSettled = "refund_settled";

	/// <summary>The money of a refund came back.</summary>
	public const string FundsReturned = "funds_returned";

	/// <summary>A subscription created a payment.</summary>
	public const string PaymentCreated = "payment_created";

	/// <summary>The subscription was changed.</summary>
	public const string Amended = "amended";

	/// <summary>The subscription took its last payment.</summary>
	public const string Finished = "finished";

	/// <summary>The subscription was paused.</summary>
	public const string Paused = "paused";

	/// <summary>The subscription was resumed.</summary>
	public const string Resumed = "resumed";

	/// <summary>A pause of the subscription is scheduled.</summary>
	public const string ScheduledPause = "scheduled_pause";

	/// <summary>A resume of the subscription is scheduled.</summary>
	public const string ScheduledResume = "scheduled_resume";

	/// <summary>The instalment schedule could not be created.</summary>
	public const string CreationFailed = "creation_failed";

	/// <summary>The instalment schedule took all its payments.</summary>
	public const string Completed = "completed";

	/// <summary>The billing request was fulfilled.</summary>
	public const string Fulfilled = "fulfilled";
}
