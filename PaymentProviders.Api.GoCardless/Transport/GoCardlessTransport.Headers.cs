using System.Net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.GoCardless.Transport;

internal sealed partial class GoCardlessTransport
{
	public IDictionary<string, string> Headers(GoCardlessRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();
		if (requestOptions?.IdempotencyKey != null)
			headers["Idempotency-Key"] = requestOptions.IdempotencyKey;
		if (requestOptions?.AcceptLanguage != null)
			headers["Accept-Language"] = requestOptions.AcceptLanguage;
		return headers;
	}

	private static GoCardlessError ParseError(string? body, HttpStatusCode status)
	{
		var found = ReadObject(body)?["error"];
		if (found?.Type == JTokenType.String)
			return Unreadable((string)found!);

		if (found is JObject json)
		{
			try
			{
				var error = json.ToObject<GoCardlessError>(JsonSerializer.Create(ErrorSettings));
				if (error != null)
					return error;
			}
			catch (JsonException)
			{
				// the body is kept as text below
			}
		}

		return Unreadable(string.IsNullOrWhiteSpace(body) ? status.ToString() : body!);
	}

	private static readonly JsonSerializerSettings ErrorSettings = new()
	{
		ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver
		{
			NamingStrategy = new Newtonsoft.Json.Serialization.SnakeCaseNamingStrategy()
		}
	};

	private static GoCardlessError Unreadable(string message) => new() { Message = message };
}
