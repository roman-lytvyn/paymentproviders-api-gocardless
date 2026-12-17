using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Webhooks;

/// <summary>
/// Checks that a webhook comes from GoCardless: <c>Webhook-Signature</c> holds the HMAC-SHA256 of the body, keyed
/// with the secret of the webhook endpoint.
/// </summary>
public class GoCardlessWebhookVerifier
{
	private readonly byte[][] _keys;

	/// <param name="secrets">The webhook endpoint secrets to accept, for example the old and the new one.</param>
	public GoCardlessWebhookVerifier(params string[] secrets)
	{
		if (secrets == null || secrets.Length == 0 || secrets.Any(string.IsNullOrWhiteSpace))
			throw new ArgumentException("A secret is required.", nameof(secrets));

		_keys = secrets.Select(Encoding.UTF8.GetBytes).ToArray();
	}

	/// <param name="signature">Value of the <c>Webhook-Signature</c> header.</param>
	/// <param name="body">The request body exactly as received.</param>
	public bool Verify(string? signature, string? body)
	{
		if (string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(body))
			return false;

		var content = Encoding.UTF8.GetBytes(body!);
		var matched = false;
		foreach (var key in _keys)
		{
			using var hmac = new HMACSHA256(key);
			var expected = BitConverter.ToString(hmac.ComputeHash(content)).Replace("-", "").ToLowerInvariant();
			matched |= FixedTimeEquals(signature!, expected);
		}

		return matched;
	}

	/// <summary>Reads a verified webhook.</summary>
	public static GoCardlessWebhook Parse(string body) =>
		JsonConvert.DeserializeObject<GoCardlessWebhook>(body, GoCardlessTransport.JsonSettings)
		?? throw new ArgumentException("The body holds no webhook.", nameof(body));

	private static bool FixedTimeEquals(string left, string right)
	{
		if (left.Length != right.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < left.Length; i++)
			difference |= left[i] ^ right[i];
		return difference == 0;
	}
}
