using System.Net;

namespace PaymentProviders.Api.GoCardless;

/// <summary>The outcome of one GoCardless call. API errors are returned here, not thrown.</summary>
public partial class GoCardlessResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error GoCardless returned, when the call failed.</summary>
	public GoCardlessError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
