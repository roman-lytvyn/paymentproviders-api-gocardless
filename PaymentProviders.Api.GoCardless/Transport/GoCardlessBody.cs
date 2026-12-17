namespace PaymentProviders.Api.GoCardless.Transport;

/// <summary>GoCardless expects the fields of a request under the name of the resource, such as <c>payments</c>, or <c>data</c>.</summary>
internal static class GoCardlessBody
{
	public static IDictionary<string, object> Wrap(string key, object? request) =>
		new Dictionary<string, object> { [key] = request ?? new object() };
}
