namespace PaymentProviders.Api.GoCardless;

/// <summary>Headers of a single call.</summary>
public class GoCardlessRequestOptions
{
	/// <summary>
	/// <c>Idempotency-Key</c>: send the same key again to repeat a create call without creating a second resource.
	/// </summary>
	public string? IdempotencyKey { get; set; }

	/// <summary><c>Accept-Language</c>, for example the language of a mandate PDF.</summary>
	public string? AcceptLanguage { get; set; }
}
