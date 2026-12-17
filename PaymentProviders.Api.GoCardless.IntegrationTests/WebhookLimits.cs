using System.Reflection;
using PaymentProviders.Api.GoCardless.Webhooks;

namespace PaymentProviders.Api.GoCardless.IntegrationTests;

/// <summary>
/// The event actions of <see cref="GoCardlessEventActions"/> no test can have delivered, each with the reason.
/// Creating a mandate, activating it and confirming a payment are caused by API calls and the sandbox simulator and are
/// delivered for real, see <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	/// <summary>The actions the delivery tests receive.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = new[] { GoCardlessEventActions.Created, GoCardlessEventActions.Active, GoCardlessEventActions.Confirmed };

	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();
		foreach (var action in LibraryActions().Except(Delivered))
			reasons[action] = Reason(action);
		return reasons;
	}

	private static string Reason(string action)
	{
		if (action.Contains("customer_approval") || action.Contains("blocked") || action.Contains("resubmission"))
			return "Follows a decision of the payer or of the bank, which no sandbox scenario plays.";
		if (action.Contains("charge") || action.Contains("refund") || action.Contains("paid") || action.Contains("funds") || action.Contains("late_failure"))
			return "Follows a payout, a refund or a dispute, which the sandbox creates only after a delay the tests do not wait for.";
		if (action.Contains("pause") || action.Contains("resume") || action.Contains("finished") || action.Contains("completed") || action.Contains("fulfilled"))
			return "Follows a subscription, an instalment schedule or a billing request that runs for longer than a test.";
		return "Follows an action no test of the sandbox account performs.";
	}

	/// <summary>Every action constant of the library, so that a new one cannot be left out of the reasons.</summary>
	public static IEnumerable<string> LibraryActions() =>
		typeof(GoCardlessEventActions).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
