using System.Reflection;
using PaymentProviders.Api.GoCardless.Webhooks;

namespace PaymentProviders.Api.GoCardless.IntegrationTests;

/// <summary>
/// The event actions of <see cref="GoCardlessEventActions"/> no test can have delivered, each with the reason.
/// The actions in <see cref="Delivered"/> are caused by API calls and scenarios of the sandbox simulator and are
/// delivered for real, see <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	/// <summary>The actions the delivery tests receive.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = new[]
	{
		GoCardlessEventActions.Created, GoCardlessEventActions.Active, GoCardlessEventActions.Confirmed,
		GoCardlessEventActions.Failed, GoCardlessEventActions.Expired, GoCardlessEventActions.Transferred,
		GoCardlessEventActions.Submitted, GoCardlessEventActions.PaidOut, GoCardlessEventActions.ChargedBack,
		GoCardlessEventActions.ChargebackSettled, GoCardlessEventActions.LateFailureSettled
	};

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
		if (action.Contains("customer_approval"))
			return "The simulator plays it only on a mandate that waits for the approval of the customer, which no scheme of the sandbox account enters.";
		if (action.Contains("refund") || action == GoCardlessEventActions.FundsReturned)
			return "Follows a refund, which is disabled for the creditor of the account.";
		if (action.Contains("pause") || action.Contains("resume") || action == GoCardlessEventActions.Finished || action == GoCardlessEventActions.Paused || action == GoCardlessEventActions.Resumed)
			return "Follows a subscription or an instalment schedule that runs for longer than a test; the simulator has no scenario for it.";
		return "No scenario of the simulator causes it, and no call of the tests does.";
	}

	/// <summary>Every action constant of the library, so that a new one cannot be left out of the reasons.</summary>
	public static IEnumerable<string> LibraryActions() =>
		typeof(GoCardlessEventActions).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
