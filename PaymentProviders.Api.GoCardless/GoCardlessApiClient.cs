using System.Net.Http.Headers;
using PaymentProviders.Api.Core;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless;

/// <summary>
/// Entry point of the GoCardless API. Each resource is a property with its operations; every call returns a
/// <see cref="GoCardlessResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class GoCardlessApiClient
{
	private const string ApiVersion = "2015-07-06";

	/// <summary>Creates the client.</summary>
	/// <param name="settings">Access token, environment and client options.</param>
	/// <param name="logger">Receives every request and response, including the access token.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public GoCardlessApiClient(GoCardlessApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.AccessToken))
			throw new ArgumentException("AccessToken is required.", nameof(settings));

		var transportHandler = innerHandler ?? new HttpClientHandler();
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var address = settings.Environment == GoCardlessEnvironment.Live
			? "https://api.gocardless.com"
			: "https://api-sandbox.gocardless.com";
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri(address) };
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.GoCardless", typeof(GoCardlessApiClient).Assembly.GetName().Version?.ToString(3)));
		httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", settings.AccessToken);
		httpClient.DefaultRequestHeaders.Add("GoCardless-Version", ApiVersion);
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		CreateServices(new GoCardlessTransport(settings, _ => httpClient));
	}

	/// <summary>Creates a client. An access token belongs to one environment, so pass the one it was created in.</summary>
	public static GoCardlessApiClient Create(string accessToken, GoCardlessEnvironment environment = GoCardlessEnvironment.Sandbox) =>
		new(new GoCardlessApiSettings { AccessToken = accessToken, Environment = environment });
}
