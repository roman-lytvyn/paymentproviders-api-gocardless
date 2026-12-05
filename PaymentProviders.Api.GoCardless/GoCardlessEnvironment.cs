namespace PaymentProviders.Api.GoCardless;

/// <summary>A GoCardless environment.</summary>
public enum GoCardlessEnvironment
{
	/// <summary><c>https://api-sandbox.gocardless.com</c>, for testing.</summary>
	Sandbox,

	/// <summary><c>https://api.gocardless.com</c>, where real money moves.</summary>
	Live
}
