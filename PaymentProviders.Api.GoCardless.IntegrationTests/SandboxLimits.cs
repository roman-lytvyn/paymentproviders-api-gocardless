namespace PaymentProviders.Api.GoCardless.IntegrationTests;

/// <summary>Endpoints no test can call successfully with the account as it is set up, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "Only partner integrations that were authorised through OAuth by the merchant may call it, not an access token of an account.",
			"POST /creditors",
			"PUT /creditors/{identity}",
			"POST /creditor_bank_accounts",
			"GET /creditor_bank_accounts/{identity}",
			"POST /creditor_bank_accounts/{identity}/actions/disable",
			"POST /scheme_identifiers",
			"GET /scheme_identifiers/{identity}",
			"GET /verification_details",
			"POST /verification_details",
			"POST /branding/logos",
			"POST /branding/payer_themes");

		Add(reasons, "The API answers 403 for it: reading the bank details of a transferred mandate is open only to integrations that GoCardless has enabled for it.",
			"GET /transferred_mandates/{identity}");

		Add(reasons, "The API answers 500 for it on an expired mandate, so the call cannot be tested reliably in the sandbox.",
			"POST /mandates/{identity}/actions/reinstate");

		Add(reasons, "The API answers 422 although the customer has an email; the notification needs a setup of the account that the sandbox does not offer.",
			"POST /billing_requests/{identity}/actions/notify");

		Add(reasons, "Needs a bank authorisation of the payer through Open Banking, which only a real bank login completes.",
			"POST /bank_authorisations",
			"GET /bank_authorisations/{identity}",
			"GET /bank_account_details/{identity}",
			"POST /bank_account_holder_verifications",
			"GET /bank_account_holder_verifications/{identity}");

		Add(reasons, "Needs the mandate import feature, which GoCardless enables per account.",
			"POST /mandate_imports",
			"GET /mandate_imports/{identity}",
			"POST /mandate_imports/{identity}/actions/cancel",
			"POST /mandate_imports/{identity}/actions/submit",
			"GET /mandate_import_entries",
			"POST /mandate_import_entries");

		Add(reasons, "Needs the outbound payments and payment accounts features, which GoCardless enables per account.",
			"GET /outbound_payments",
			"POST /outbound_payments",
			"GET /outbound_payments/stats",
			"POST /outbound_payments/withdrawal",
			"GET /outbound_payments/{identity}",
			"PUT /outbound_payments/{identity}",
			"POST /outbound_payments/{identity}/actions/approve",
			"POST /outbound_payments/{identity}/actions/cancel",
			"GET /outbound_payment_imports",
			"POST /outbound_payment_imports",
			"GET /outbound_payment_imports/{identity}",
			"GET /outbound_payment_import_entries",
			"GET /payment_accounts",
			"GET /payment_accounts/{identity}",
			"GET /payment_accounts/{identity}/transactions",
			"GET /payment_account_transactions/{identity}",
			"GET /negative_balance_limits",
			"GET /funds_availability/{identity}");

		Add(reasons, "The API answers 403 invalid_api_usage: exports are disabled for the account.",
			"GET /exports",
			"GET /exports/{identity}");

		Add(reasons, "Needs a customer notification, which GoCardless sends only to an integrator that is authorised to deliver its own.",
			"POST /customer_notifications/{identity}/actions/handle");

		Add(reasons, "Needs the id of a tax rate, which the sandbox does not list for an account without a tax jurisdiction.",
			"GET /tax_rates/{identity}");

		Add(reasons, "Accepted only for a customer that GoCardless has asked for a date of birth, which no sandbox flow does.",
			"POST /customers/{identity}/date_of_birth");

		Add(reasons, "The API answers 403 invalid_api_usage: this endpoint is disabled for the creditor of the account.",
			"POST /refunds",
			"GET /refunds/{identity}",
			"PUT /refunds/{identity}");

		return reasons;
	}

	private static void Add(Dictionary<string, string> reasons, string reason, params string[] endpoints)
	{
		foreach (var endpoint in endpoints)
			reasons[endpoint] = reason;
	}
}
