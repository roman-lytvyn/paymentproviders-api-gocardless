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

		Add(reasons, "Follows a payout, which the sandbox creates only for payments that were paid out and then after a delay the tests do not wait for.",
			"GET /payouts/{identity}",
			"PUT /payouts/{identity}",
			"GET /payout_items");

		Add(reasons, "Needs a payment that failed and a mandate that can still collect it.",
			"POST /payments/{identity}/actions/retry");

		Add(reasons, "Needs a cancelled mandate that the bank allows to be reinstated.",
			"POST /mandates/{identity}/actions/reinstate");

		Add(reasons, "Needs a mandate that the customer moved to another bank, which no sandbox scenario simulates.",
			"GET /transferred_mandates/{identity}");

		Add(reasons, "A step of the hosted payment page, which the payer completes in the browser; an API call cannot take it for the payer.",
			"POST /billing_request_flows/{identity}/actions/initialise",
			"POST /billing_requests/create_with_actions",
			"POST /billing_requests/{identity}/actions/choose_currency",
			"POST /billing_requests/{identity}/actions/collect_bank_account",
			"POST /billing_requests/{identity}/actions/collect_customer_details",
			"POST /billing_requests/{identity}/actions/confirm_payer_details",
			"POST /billing_requests/{identity}/actions/fallback",
			"POST /billing_requests/{identity}/actions/fulfil",
			"POST /billing_requests/{identity}/actions/notify",
			"POST /billing_requests/{identity}/actions/select_institution",
			"GET /billing_requests/{identity}/institutions");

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

		Add(reasons, "Answers with a PDF or a file that exists only after a request of the account, so no call of the tests creates one.",
			"POST /mandate_pdfs",
			"GET /exports",
			"GET /exports/{identity}");

		Add(reasons, "Needs a customer notification, which GoCardless sends only to an integrator that is authorised to deliver its own.",
			"POST /customer_notifications/{identity}/actions/handle");

		Add(reasons, "Needs the id of a tax rate, which the sandbox does not list for an account without a tax jurisdiction.",
			"GET /tax_rates/{identity}");

		Add(reasons, "Needs a webhook delivered to the endpoint of the account, which the delivery tests do only with an inbox; see WebhookDeliveryTests.",
			"GET /webhooks",
			"GET /webhooks/{identity}",
			"POST /webhooks/{identity}/actions/retry");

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
