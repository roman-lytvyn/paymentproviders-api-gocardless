using PaymentProviders.Api.GoCardless.Models;

namespace PaymentProviders.Api.GoCardless.UnitTests;

public class RequestTests
{
	[Test]
	public async Task SendsTheFieldsUnderTheNameOfTheResource()
	{
		var stub = new StubHandler();

		await stub.Client().Payments.CreateAsync(new PaymentCreateRequest
		{
			Amount = 1000,
			Currency = PaymentCreateRequestCurrency.Gbp,
			Links = new PaymentCreateRequestLinks { Mandate = "MD123" }
		});

		Assert.That(stub.Requests[0].RequestUri!.AbsoluteUri, Is.EqualTo("https://api-sandbox.gocardless.com/payments"));
		Assert.That(stub.ContentTypes[0], Does.StartWith("application/json"));
		Assert.That(stub.Bodies[0], Is.EqualTo(
			"""{"payments":{"amount":1000,"currency":"GBP","links":{"mandate":"MD123"}}}"""));
	}

	[Test]
	public async Task SendsTheAmountsOfAnInstalmentSchedule()
	{
		var stub = new StubHandler();

		await stub.Client().InstalmentSchedules.CreateWithScheduleAsync(new InstalmentScheduleCreateWithScheduleRequest
		{
			Instalments = new InstalmentScheduleCreateWithScheduleRequestInstalments { Amounts = new List<long> { 1000, 2000 }, Interval = 1 }
		});

		Assert.That(stub.Bodies[0], Does.Contain("\"amounts\":[1000,2000]"));
	}

	[Test]
	public async Task SendsABlockByReferenceUnderTheBlocksKey()
	{
		var stub = new StubHandler();

		await stub.Client().Blocks.BlockByRefAsync(new BlockBlockByRefRequest { ReferenceType = "customer", ReferenceValue = "CU123" });

		Assert.That(stub.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/blocks/block_by_ref"));
		Assert.That(stub.Bodies[0], Is.EqualTo("""{"blocks":{"reference_type":"customer","reference_value":"CU123"}}"""));
	}

	[Test]
	public async Task SendsAnActionWithoutFieldsAsAnEmptyObject()
	{
		var stub = new StubHandler();

		await stub.Client().Payments.CancelAsync("PM123");

		Assert.That(stub.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/payments/PM123/actions/cancel"));
		Assert.That(stub.Bodies[0], Is.EqualTo("""{"data":{}}"""));
	}

	[Test]
	public async Task WritesTheFiltersOfAList()
	{
		var stub = new StubHandler();

		await stub.Client().Payments.ListAsync(new PaymentsListOptions
		{
			Limit = 20,
			After = "PM123",
			CreatedAt = new Dictionary<string, string> { ["gt"] = "2026-01-01T00:00:00Z" }
		});

		var query = Uri.UnescapeDataString(stub.Requests[0].RequestUri!.Query);
		Assert.That(query, Does.Contain("limit=20"));
		Assert.That(query, Does.Contain("after=PM123"));
		Assert.That(query, Does.Contain("created_at[gt]=2026-01-01T00:00:00Z"));
	}

	[Test]
	public async Task SendsTheHeadersOfASingleCall()
	{
		var stub = new StubHandler();

		await stub.Client().Payments.CreateAsync(new PaymentCreateRequest { Amount = 1000 },
			new GoCardlessRequestOptions { IdempotencyKey = "order-1", AcceptLanguage = "fr" });

		Assert.That(stub.Requests[0].Headers.GetValues("Idempotency-Key"), Is.EqualTo(new[] { "order-1" }));
		Assert.That(stub.Requests[0].Headers.AcceptLanguage.ToString(), Is.EqualTo("fr"));
	}

	[Test]
	public async Task GoesToTheLiveAddressOnlyWhenAsked()
	{
		var stub = new StubHandler();
		var client = new GoCardlessApiClient(
			new GoCardlessApiSettings { AccessToken = "test-token", Environment = GoCardlessEnvironment.Live },
			innerHandler: stub);

		await client.Customers.ListAsync();

		Assert.That(stub.Requests[0].RequestUri!.Host, Is.EqualTo("api.gocardless.com"));
	}
}
