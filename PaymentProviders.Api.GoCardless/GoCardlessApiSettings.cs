namespace PaymentProviders.Api.GoCardless;

/// <summary>Connection settings of a <see cref="GoCardlessApiClient"/>.</summary>
public class GoCardlessApiSettings
{
	/// <summary>Access token from the GoCardless Dashboard.</summary>
	public string AccessToken { get; set; } = null!;

	/// <summary>Where the requests go. The sandbox unless set to <see cref="GoCardlessEnvironment.Live"/>.</summary>
	public GoCardlessEnvironment Environment { get; set; } = GoCardlessEnvironment.Sandbox;

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
