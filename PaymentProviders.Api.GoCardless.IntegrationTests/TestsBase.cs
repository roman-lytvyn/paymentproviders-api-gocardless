namespace PaymentProviders.Api.GoCardless.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the GoCardless sandbox with an access token of a sandbox account. They are
/// skipped (not failed) when no token is configured, see <see cref="GoCardlessTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static GoCardlessApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static GoCardlessApiClient Api
	{
		get
		{
			if (!GoCardlessTestConfig.IsComplete)
				Assert.Ignore("Set GOCARDLESS_ACCESS_TOKEN (or GOCARDLESS_KEY_FILE) to an access token of a GoCardless sandbox account to run the integration tests.");

			return _client ??= new GoCardlessApiClient(new GoCardlessApiSettings
			{
				AccessToken = GoCardlessTestConfig.AccessToken!,
				Environment = GoCardlessEnvironment.Sandbox,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless GoCardless accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(GoCardlessResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>
	/// Repeats a call that the sandbox refuses with <c>invalid_state</c> while the resource is still being set up, and
	/// returns the first answer that is not that refusal.
	/// </summary>
	protected static async Task<GoCardlessResponse<T>> WhenReadyAsync<T>(Func<Task<GoCardlessResponse<T>>> call)
	{
		var response = await call();
		for (var attempt = 0; attempt < 6 && response.Error?.Type == "invalid_state"; attempt++)
		{
			await Task.Delay(TimeSpan.FromSeconds(3));
			response = await call();
		}
		return response;
	}

	/// <summary>Fails the test unless GoCardless refused the call with an error of the 4xx kind.</summary>
	protected static void Refused(GoCardlessResponse response, string? type = null)
	{
		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
		if (type != null)
			Assert.That(response.Error!.Type, Is.EqualTo(type), Describe(response));
	}

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(GoCardlessResponse response) =>
		$"{(int)response.StatusCode}: {response.Error}";

	/// <summary>A value that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>Creates a customer and returns its id.</summary>
	protected static async Task<string> CreateCustomerAsync()
	{
		var suffix = Guid.NewGuid().ToString("N")[..8];
		return Ok(await Api.Customers.CreateAsync(new CustomerCreateRequest
		{
			GivenName = "Jane",
			FamilyName = "Doe",
			Email = $"jane.doe.{suffix}@example.com",
			AddressLine1 = "1 Example Street",
			City = "London",
			PostalCode = "EC1A 1AA",
			CountryCode = "GB"
		})).Customers!.Id!;
	}

	/// <summary>Adds a sandbox UK bank account to a customer and returns its id.</summary>
	protected static async Task<string> CreateBankAccountAsync(string customerId) =>
		Ok(await Api.CustomerBankAccounts.CreateAsync(new CustomerBankAccountCreateRequest
		{
			AccountHolderName = "Jane Doe",
			AccountNumber = "55779911",
			BranchCode = "200000",
			CountryCode = "GB",
			Links = new CustomerBankAccountCreateRequestLinks { Customer = customerId }
		})).CustomerBankAccounts!.Id!;

	/// <summary>Creates a Bacs mandate on a bank account and returns its id.</summary>
	protected static async Task<string> CreateMandateAsync(string bankAccountId) =>
		Ok(await Api.Mandates.CreateAsync(new MandateCreateRequest
		{
			Scheme = "bacs",
			Links = new MandateCreateRequestLinks { CustomerBankAccount = bankAccountId }
		})).Mandates!.Id!;

	/// <summary>Creates a customer with a bank account and a mandate, and returns the id of the mandate.</summary>
	protected static async Task<string> CreateNewMandateAsync() =>
		await CreateMandateAsync(await CreateBankAccountAsync(await CreateCustomerAsync()));

	/// <summary>Plays a sandbox scenario, such as <c>mandate_activated</c>, on a mandate or payment.</summary>
	protected static async Task SimulateAsync(string scenario, string resourceId)
	{
		var response = await Api.ScenarioSimulators.RunAsync(scenario, new ScenarioSimulatorRunRequest
		{
			Links = new ScenarioSimulatorRunRequestLinks { Resource = resourceId }
		});
		Assert.That(response.IsSuccess, Is.True, Describe(response));
	}

	/// <summary>Creates a payment of a few pounds on a mandate and returns its id.</summary>
	protected static async Task<string> CreatePaymentAsync(string mandateId) =>
		Ok(await Api.Payments.CreateAsync(new PaymentCreateRequest
		{
			Amount = 1000,
			Currency = "GBP",
			Links = new PaymentCreateRequestLinks { Mandate = mandateId }
		}, new GoCardlessRequestOptions { IdempotencyKey = Guid.NewGuid().ToString() })).Payments!.Id!;
}
