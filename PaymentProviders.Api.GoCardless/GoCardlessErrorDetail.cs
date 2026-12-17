namespace PaymentProviders.Api.GoCardless;

/// <summary>One problem of a <see cref="GoCardlessError"/>.</summary>
public class GoCardlessErrorDetail
{
	/// <summary>Key of the problem, such as <c>mandate_is_inactive</c>.</summary>
	public string? Reason { get; set; }

	public string? Message { get; set; }

	/// <summary>The field of the request that is wrong, for validation errors.</summary>
	public string? Field { get; set; }

	/// <summary>Where the field is in the request body.</summary>
	public string? RequestPointer { get; set; }

	/// <summary>Identifiers of resources related to the problem.</summary>
	public IReadOnlyDictionary<string, string>? Links { get; set; }

	public override string ToString() => $"{Field} {Message ?? Reason}".Trim();
}
