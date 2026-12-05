namespace PaymentProviders.Api.GoCardless;

/// <summary>The error GoCardless returned.</summary>
public class GoCardlessError
{
	/// <summary>What went wrong.</summary>
	public string? Message { get; set; }

	/// <summary>Kind of the error: <c>gocardless</c>, <c>invalid_api_usage</c>, <c>invalid_state</c> or <c>validation_failed</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The HTTP status code as GoCardless reports it.</summary>
	public int? Code { get; set; }

	/// <summary>Identifier of the request, to quote to GoCardless support.</summary>
	public string? RequestId { get; set; }

	/// <summary>Page of the documentation about this error.</summary>
	public string? DocumentationUrl { get; set; }

	/// <summary>The single problems behind the error.</summary>
	public IReadOnlyList<GoCardlessErrorDetail> Errors { get; set; } = new List<GoCardlessErrorDetail>();

	/// <summary>
	/// Identifier of the resource that already exists, when a create call repeated an idempotency key
	/// (reason <c>idempotent_creation_conflict</c>).
	/// </summary>
	public string? ConflictingResourceId => Errors
		.Where(detail => detail.Reason == "idempotent_creation_conflict")
		.Select(detail => detail.Links != null && detail.Links.TryGetValue("conflicting_resource_id", out var id) ? id : null)
		.FirstOrDefault(id => id != null);

	public override string ToString() => string.Join(" ",
		new[] { Type, Message }.Concat(Errors.Select(detail => detail.ToString())).Where(text => !string.IsNullOrEmpty(text)));
}
