using System.Text.Json;

namespace PaymentProviders.Api.GoCardless.IntegrationTests;

/// <summary>
/// Settings of the GoCardless sandbox account the integration tests run against. Each value comes from an environment
/// variable, with a JSON key file as the fallback. The file is named by <c>GOCARDLESS_KEY_FILE</c> and holds the
/// members named in brackets:
/// <list type="bullet">
/// <item><c>GOCARDLESS_ACCESS_TOKEN</c> [<c>accessToken</c>] - an access token created in the GoCardless sandbox dashboard.</item>
/// <item><c>GOCARDLESS_WEBHOOK_SECRET</c> [<c>webhookSecret</c>] - optional: the secret of the webhook endpoint of the sandbox account.</item>
/// <item><c>GOCARDLESS_WEBHOOK_CHANNEL</c> [<c>webhookChannel</c>] - optional: the channel of the webhook inbox that the
/// webhook endpoint of the sandbox account points to, see <see cref="WebhookInbox"/>.</item>
/// </list>
/// </summary>
public static class GoCardlessTestConfig
{
	public static string? AccessToken => Read("GOCARDLESS_ACCESS_TOKEN", "accessToken");

	public static string? WebhookSecret => Read("GOCARDLESS_WEBHOOK_SECRET", "webhookSecret");

	public static string? WebhookChannel => Read("GOCARDLESS_WEBHOOK_CHANNEL", "webhookChannel");

	public static bool IsComplete => AccessToken != null;

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("GOCARDLESS_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return property.Value.GetString();
		return null;
	}
}
