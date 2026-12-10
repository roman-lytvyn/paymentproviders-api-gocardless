namespace PaymentProviders.Api.GoCardless;

/// <summary>The values of <see cref="GoCardlessError.Type"/> that GoCardless documents.</summary>
public static class GoCardlessErrorTypes
{
	/// <summary>A problem on the side of GoCardless.</summary>
	public const string GoCardless = "gocardless";

	/// <summary>The request is malformed, unauthorised or not allowed.</summary>
	public const string InvalidApiUsage = "invalid_api_usage";

	/// <summary>The resource is in a state that does not allow the call.</summary>
	public const string InvalidState = "invalid_state";

	/// <summary>A field of the request is missing or invalid; <see cref="GoCardlessError.Errors"/> names them.</summary>
	public const string ValidationFailed = "validation_failed";
}
