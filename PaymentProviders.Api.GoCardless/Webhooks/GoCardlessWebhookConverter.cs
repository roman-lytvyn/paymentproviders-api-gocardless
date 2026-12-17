using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.GoCardless.Models;

namespace PaymentProviders.Api.GoCardless.Webhooks;

/// <summary>Reads the body of a webhook into a <see cref="GoCardlessWebhook"/>.</summary>
internal sealed class GoCardlessWebhookConverter : JsonConverter
{
	public override bool CanWrite => false;

	public override bool CanConvert(Type objectType) => objectType == typeof(GoCardlessWebhook);

	public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
			return null;

		// Timestamps stay as the text GoCardless wrote.
		reader.DateParseHandling = DateParseHandling.None;
		var json = JObject.Load(reader);
		return new GoCardlessWebhook
		{
			Events = json["events"] is JArray events ? events.ToObject<List<GoCardlessEvent>>(serializer) ?? new List<GoCardlessEvent>() : new List<GoCardlessEvent>(),
			Meta = json["meta"] is JObject meta ? new GoCardlessWebhookMeta { WebhookId = Text(meta["webhook_id"]) } : null
		};
	}

	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
		throw new NotSupportedException();

	private static string? Text(JToken? token) => token == null || token.Type == JTokenType.Null ? null : (string?)token;
}
