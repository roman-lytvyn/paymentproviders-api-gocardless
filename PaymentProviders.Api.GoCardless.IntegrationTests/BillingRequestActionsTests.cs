namespace PaymentProviders.Api.GoCardless.IntegrationTests;

/// <summary>The steps of a billing request that an integration with its own payment page takes through the API.</summary>
public class BillingRequestActionsTests : TestsBase
{
	[Test]
	public async Task MandateRequest_IsCompletedStepByStepAndFulfilled()
	{
		var id = await CreateMandateRequestAsync();

		Ok(await Api.BillingRequests.ChooseCurrencyAsync(id, new BillingRequestChooseCurrencyRequest { Currency = "GBP" }));
		await CollectCustomerDetailsAsync(id);
		Ok(await Api.BillingRequests.CollectBankAccountAsync(id, new BillingRequestCollectBankAccountRequest
		{
			AccountHolderName = "Jane Doe",
			AccountNumber = "55779911",
			BranchCode = "200000",
			CountryCode = "GB"
		}));
		Ok(await Api.BillingRequests.ConfirmPayerDetailsAsync(id, new BillingRequestConfirmPayerDetailsRequest()));
		var fulfilled = Ok(await Api.BillingRequests.FulfilAsync(id, new BillingRequestFulfilRequest())).BillingRequests!;

		Assert.That(fulfilled.Status, Is.EqualTo(BillingRequestStatus.Fulfilled));
	}

	[Test]
	public async Task PaymentRequest_FallsBackAndSelectsAnInstitution()
	{
		var fallback = Ok(await Api.BillingRequests.CreateAsync(new BillingRequestCreateRequest
		{
			FallbackEnabled = true,
			PaymentRequest = new BillingRequestCreateRequestPaymentRequest { Amount = 1000, Currency = "GBP", Description = "Fallback" }
		})).BillingRequests!.Id!;
		Ok(await Api.BillingRequests.FallbackAsync(fallback));

		var id = Ok(await Api.BillingRequests.CreateAsync(new BillingRequestCreateRequest
		{
			PaymentRequest = new BillingRequestCreateRequestPaymentRequest { Amount = 1000, Currency = "GBP", Description = "Institution" }
		})).BillingRequests!.Id!;
		var institutions = Ok(await Api.Institutions.ListForBillingRequestAsync(id, new InstitutionsListForBillingRequestOptions { CountryCode = "GB" })).Institutions!;
		Assert.That(institutions, Is.Not.Empty);

		Ok(await Api.BillingRequests.SelectInstitutionAsync(id, new BillingRequestSelectInstitutionRequest { CountryCode = "GB", Institution = institutions.First().Id }));
	}

	[Test]
	public async Task BillingRequestFlow_IsInitialised()
	{
		var id = await CreateMandateRequestAsync();
		var flow = Ok(await Api.BillingRequestFlows.CreateAsync(new BillingRequestFlowCreateRequest
		{
			RedirectUri = "https://example.com/thanks",
			Links = new BillingRequestFlowCreateRequestLinks { BillingRequest = id }
		})).BillingRequestFlows!;

		Ok(await Api.BillingRequestFlows.InitialiseAsync(flow.Id!));
	}

	[Test]
	public async Task BillingRequest_IsCreatedWithItsActions()
	{
		var created = Ok(await Api.BillingRequests.CreateWithActionsAsync(new BillingRequestWithActionCreateWithActionsRequest
		{
			MandateRequest = new BillingRequestWithActionCreateWithActionsRequestMandateRequest { Currency = "GBP" }
		}));

		Assert.That(created.BillingRequestWithActions?.BillingRequests?.Id, Is.Not.Null);
	}

	private static async Task<string> CreateMandateRequestAsync() =>
		Ok(await Api.BillingRequests.CreateAsync(new BillingRequestCreateRequest
		{
			MandateRequest = new BillingRequestCreateRequestMandateRequest { Currency = "GBP", Scheme = "bacs" }
		})).BillingRequests!.Id!;

	private static async Task CollectCustomerDetailsAsync(string id) =>
		Ok(await Api.BillingRequests.CollectCustomerDetailsAsync(id, new BillingRequestCollectCustomerDetailsRequest
		{
			Customer = new BillingRequestCollectCustomerDetailsRequestCustomer { Email = $"jane.doe.{Guid.NewGuid():N}@example.com", GivenName = "Jane", FamilyName = "Doe" },
			CustomerBillingDetail = new BillingRequestCollectCustomerDetailsRequestCustomerBillingDetail { AddressLine1 = "1 Example Street", City = "London", PostalCode = "EC1A 1AA", CountryCode = "GB" }
		}));
}
