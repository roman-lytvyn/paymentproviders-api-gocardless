namespace PaymentProviders.Api.GoCardless.IntegrationTests;

public class CustomersTests : TestsBase
{
	[Test]
	public async Task Customer_IsCreatedReadListedUpdatedAndRemoved()
	{
		var id = await CreateCustomerAsync();

		var customer = Ok(await Api.Customers.GetAsync(id)).Customers!;
		Assert.That(customer.Id, Is.EqualTo(id));
		Assert.That(customer.GivenName, Is.EqualTo("Jane"));

		var list = Ok(await Api.Customers.ListAsync(new CustomersListOptions { Limit = 100 }));
		Assert.That(list.Customers, Is.Not.Empty);

		var updated = Ok(await Api.Customers.UpdateAsync(id, new CustomerUpdateRequest { GivenName = "John" })).Customers!;
		Assert.That(updated.GivenName, Is.EqualTo("John"));

		var removed = await Api.Customers.RemoveAsync(id);
		Assert.That(removed.IsSuccess, Is.True, Describe(removed));
	}

	[Test]
	public async Task InvalidCustomer_IsAValidationError()
	{
		var response = await Api.Customers.CreateAsync(new CustomerCreateRequest { Email = "not an email" });

		Refused(response, GoCardlessErrorTypes.ValidationFailed);
		Assert.That(response.Error!.Errors, Is.Not.Empty);
	}

	[Test]
	public async Task BankAccount_IsCreatedReadListedUpdatedAndDisabled()
	{
		var customerId = await CreateCustomerAsync();
		var id = await CreateBankAccountAsync(customerId);

		var account = Ok(await Api.CustomerBankAccounts.GetAsync(id)).CustomerBankAccounts!;
		Assert.That(account.Id, Is.EqualTo(id));
		Assert.That(account.AccountHolderName, Is.EqualTo("Jane Doe").IgnoreCase);

		var list = Ok(await Api.CustomerBankAccounts.ListAsync(new CustomerBankAccountsListOptions { Customer = customerId }));
		Assert.That(list.CustomerBankAccounts!.Select(item => item.Id), Does.Contain(id));

		Ok(await Api.CustomerBankAccounts.UpdateAsync(id, new CustomerBankAccountUpdateRequest { Metadata = new Dictionary<string, string> { ["tag"] = "test" } }));

		Ok(await Api.CustomerBankAccounts.DisableAsync(id));
	}

	[Test]
	public async Task BankDetails_AreLookedUp()
	{
		Ok(await Api.BankDetailsLookups.CreateAsync(new BankDetailsLookupCreateRequest
		{
			AccountNumber = "55779911",
			BranchCode = "200000",
			CountryCode = "GB"
		}));
	}
}
