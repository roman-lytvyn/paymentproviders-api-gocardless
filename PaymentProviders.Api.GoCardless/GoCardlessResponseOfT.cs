namespace PaymentProviders.Api.GoCardless;

/// <summary>The outcome of a GoCardless call that answers with a body.</summary>
public class GoCardlessResponse<T> : GoCardlessResponse
{
	/// <summary>The parsed body of a successful call; empty when GoCardless answered without one.</summary>
	public T? Value { get; set; }
}
