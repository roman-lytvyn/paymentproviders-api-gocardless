namespace PaymentProviders.Api.GoCardless.IntegrationTests;

public class AccountTests : TestsBase
{
	[Test]
	public async Task Creditors_AreListedAndTheirResourcesRead()
	{
		var creditors = Ok(await Api.Creditors.ListAsync());
		var creditor = creditors.Creditors!.First();

		Assert.That(Ok(await Api.Creditors.GetAsync(creditor.Id!)).Creditors!.Id, Is.EqualTo(creditor.Id));
		Ok(await Api.Balances.ListAsync(new BalancesListOptions { Creditor = creditor.Id }));
		Ok(await Api.CreditorBankAccounts.ListAsync());
		Ok(await Api.SchemeIdentifiers.ListAsync());
		Ok(await Api.Payouts.ListAsync());
	}

	[Test]
	public async Task ReferenceData_IsListed()
	{
		Ok(await Api.Institutions.ListAsync(new InstitutionsListOptions { CountryCode = "GB" }));
		Ok(await Api.TaxRates.ListAsync());
		Ok(await Api.CurrencyExchangeRates.ListAsync());
	}

	[Test]
	public async Task Events_AreListedAndRead()
	{
		await CreateNewMandateAsync();

		var list = Ok(await Api.Events.ListAsync(new EventsListOptions { Limit = 5 }));
		var first = list.Events!.First();

		var one = Ok(await Api.Events.GetAsync(first.Id!)).Events!;

		Assert.That(one.Id, Is.EqualTo(first.Id));
		Assert.That(one.Action, Is.EqualTo(first.Action));
	}

	[Test]
	public async Task BillingRequest_ProvidesAFlowToAuthorise()
	{
		var request = Ok(await Api.BillingRequests.CreateAsync(new BillingRequestCreateRequest
		{
			MandateRequest = new BillingRequestCreateRequestMandateRequest { Currency = "GBP" }
		})).BillingRequests!;

		var flow = Ok(await Api.BillingRequestFlows.CreateAsync(new BillingRequestFlowCreateRequest
		{
			RedirectUri = "https://example.com/thanks",
			Links = new BillingRequestFlowCreateRequestLinks { BillingRequest = request.Id }
		})).BillingRequestFlows!;

		Assert.That(flow.AuthorisationUrl, Is.Not.Null.And.StartWith("https://"));
		Assert.That(Ok(await Api.BillingRequests.GetAsync(request.Id!)).BillingRequests!.Id, Is.EqualTo(request.Id));
		Assert.That(Ok(await Api.BillingRequests.ListAsync()).BillingRequests, Is.Not.Empty);

		Ok(await Api.BillingRequests.CancelAsync(request.Id!));
	}

	[Test]
	public async Task BillingRequestTemplate_IsCreatedReadListedAndUpdated()
	{
		var id = Ok(await Api.BillingRequestTemplates.CreateAsync(new BillingRequestTemplateCreateRequest
		{
			Name = Unique("template"),
			MandateRequestCurrency = "GBP",
			RedirectUri = "https://example.com/thanks"
		})).BillingRequestTemplates!.Id!;

		Assert.That(Ok(await Api.BillingRequestTemplates.GetAsync(id)).BillingRequestTemplates!.Id, Is.EqualTo(id));
		Assert.That(Ok(await Api.BillingRequestTemplates.ListAsync()).BillingRequestTemplates, Is.Not.Empty);
		Ok(await Api.BillingRequestTemplates.UpdateAsync(id, new BillingRequestTemplateUpdateRequest { Name = Unique("renamed") }));
	}

	[Test]
	public async Task Block_IsCreatedReadListedDisabledAndEnabled()
	{
		var id = Ok(await Api.Blocks.CreateAsync(new BlockCreateRequest
		{
			BlockType = "email",
			ResourceReference = $"{Guid.NewGuid():N}@example.com",
			ReasonType = "no_intent_to_pay"
		})).Blocks!.Id!;

		Assert.That(Ok(await Api.Blocks.GetAsync(id)).Blocks!.Id, Is.EqualTo(id));
		Assert.That(Ok(await Api.Blocks.ListAsync()).Blocks, Is.Not.Empty);
		Ok(await Api.Blocks.DisableAsync(id));
		Ok(await Api.Blocks.EnableAsync(id));
	}

	[Test]
	public async Task Blocks_AreCreatedByReference()
	{
		var customerId = await CreateCustomerAsync();

		var blocks = Ok(await Api.Blocks.BlockByRefAsync(new BlockBlockByRefRequest
		{
			ReferenceType = "customer",
			ReferenceValue = customerId,
			ReasonType = "no_intent_to_pay"
		})).Blocks!;

		Assert.That(blocks, Is.Not.Empty);
		foreach (var block in blocks)
			Ok(await Api.Blocks.DisableAsync(block.Id!));
	}

	[Test]
	public async Task UnknownCustomer_IsNotFound()
	{
		Refused(await Api.Customers.GetAsync("CU00000000000"), GoCardlessErrorTypes.InvalidApiUsage);
	}

	[Test]
	public async Task WrongToken_IsRefused()
	{
		_ = Api;
		var client = new GoCardlessApiClient(new GoCardlessApiSettings { AccessToken = "wrong" }, innerHandler: new EndpointRecorder());

		var response = await client.Customers.ListAsync();

		Refused(response);
	}

	[Test]
	public async Task Webhooks_AreListedReadAndRetried()
	{
		var webhook = Ok(await Api.Webhooks.ListAsync(new WebhooksListOptions { Limit = 1 })).Webhooks!.First();

		Assert.That(Ok(await Api.Webhooks.GetAsync(webhook.Id!)).Webhooks!.Id, Is.EqualTo(webhook.Id));
		Ok(await Api.Webhooks.RetryAsync(webhook.Id!));
	}

	[Test]
	public async Task MandatePdf_IsCreated()
	{
		var mandateId = await CreateNewMandateAsync();

		Ok(await Api.MandatePdfs.CreateAsync(new MandatePdfCreateRequest { Links = new MandatePdfCreateRequestLinks { Mandate = mandateId } }));
	}
}
