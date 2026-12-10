namespace PaymentProviders.Api.GoCardless.IntegrationTests;

public class MandatesAndPaymentsTests : TestsBase
{
	[Test]
	public async Task Mandate_IsCreatedReadListedUpdatedAndCancelled()
	{
		var id = await CreateNewMandateAsync();

		var mandate = Ok(await Api.Mandates.GetAsync(id)).Mandates!;
		Assert.That(mandate.Id, Is.EqualTo(id));
		Assert.That(mandate.Scheme, Is.EqualTo("bacs"));

		var list = Ok(await Api.Mandates.ListAsync(new MandatesListOptions { Limit = 100 }));
		Assert.That(list.Mandates, Is.Not.Empty);

		Ok(await Api.Mandates.UpdateAsync(id, new MandateUpdateRequest { Metadata = new Dictionary<string, string> { ["tag"] = "test" } }));

		var cancelled = Ok(await Api.Mandates.CancelAsync(id)).Mandates!;
		Assert.That(cancelled.Status, Is.EqualTo(MandateStatus.Cancelled));
	}

	[Test]
	public async Task ActivatedMandate_IsActive()
	{
		var id = await CreateNewMandateAsync();

		await SimulateAsync("mandate_activated", id);

		Assert.That(Ok(await Api.Mandates.GetAsync(id)).Mandates!.Status, Is.EqualTo(MandateStatus.Active));
	}

	[Test]
	public async Task Payment_IsCreatedReadListedUpdatedAndCancelled()
	{
		var mandateId = await CreateNewMandateAsync();
		var id = await CreatePaymentAsync(mandateId);

		var payment = Ok(await Api.Payments.GetAsync(id)).Payments!;
		Assert.That(payment.Id, Is.EqualTo(id));
		Assert.That(payment.Amount, Is.EqualTo(1000));
		Assert.That(payment.Currency, Is.EqualTo("GBP"));

		var list = Ok(await Api.Payments.ListAsync(new PaymentsListOptions { Mandate = mandateId }));
		Assert.That(list.Payments!.Select(item => item.Id), Does.Contain(id));

		Ok(await Api.Payments.UpdateAsync(id, new PaymentUpdateRequest { Metadata = new Dictionary<string, string> { ["tag"] = "test" } }));

		var cancelled = Ok(await Api.Payments.CancelAsync(id)).Payments!;
		Assert.That(cancelled.Status, Is.EqualTo(PaymentStatus.Cancelled));
	}

	[Test]
	public async Task RepeatedIdempotencyKey_NamesTheFirstPayment()
	{
		var mandateId = await CreateNewMandateAsync();
		var key = Guid.NewGuid().ToString();
		var request = new PaymentCreateRequest
		{
			Amount = 1000,
			Currency = "GBP",
			Links = new PaymentCreateRequestLinks { Mandate = mandateId }
		};
		var first = Ok(await Api.Payments.CreateAsync(request, new GoCardlessRequestOptions { IdempotencyKey = key })).Payments!;

		var again = await Api.Payments.CreateAsync(request, new GoCardlessRequestOptions { IdempotencyKey = key });

		Refused(again);
		Assert.That(again.Error!.ConflictingResourceId, Is.EqualTo(first.Id));
	}

	[Test]
	public async Task ConfirmedPayment_IsRefunded()
	{
		var mandateId = await CreateNewMandateAsync();
		await SimulateAsync("mandate_activated", mandateId);
		var paymentId = await CreatePaymentAsync(mandateId);
		await SimulateAsync("payment_confirmed", paymentId);

		var refund = Ok(await Api.Refunds.CreateAsync(new RefundCreateRequest
		{
			Amount = 500,
			TotalAmountConfirmation = 500,
			Links = new RefundCreateRequestLinks { Payment = paymentId }
		})).Refunds!;

		Assert.That(Ok(await Api.Refunds.GetAsync(refund.Id!)).Refunds!.Id, Is.EqualTo(refund.Id));
		Ok(await Api.Refunds.UpdateAsync(refund.Id!, new RefundUpdateRequest { Metadata = new Dictionary<string, string> { ["tag"] = "test" } }));
		Assert.That(Ok(await Api.Refunds.ListAsync(new RefundsListOptions { Payment = paymentId })).Refunds, Is.Not.Empty);
	}

	[Test]
	public async Task Subscription_IsCreatedReadListedUpdatedPausedResumedAndCancelled()
	{
		var mandateId = await CreateNewMandateAsync();
		await SimulateAsync("mandate_activated", mandateId);

		var id = Ok(await Api.Subscriptions.CreateAsync(new SubscriptionCreateRequest
		{
			Amount = 1500,
			Currency = "GBP",
			IntervalUnit = "monthly",
			Links = new SubscriptionCreateRequestLinks { Mandate = mandateId }
		})).Subscriptions!.Id!;

		Assert.That(Ok(await Api.Subscriptions.GetAsync(id)).Subscriptions!.Id, Is.EqualTo(id));
		Assert.That(Ok(await Api.Subscriptions.ListAsync(new SubscriptionsListOptions { Mandate = mandateId })).Subscriptions!.Select(item => item.Id), Does.Contain(id));
		Ok(await Api.Subscriptions.UpdateAsync(id, new SubscriptionUpdateRequest { Name = "Updated" }));
		Ok(await Api.Subscriptions.PauseAsync(id));
		Ok(await Api.Subscriptions.ResumeAsync(id));

		var cancelled = Ok(await Api.Subscriptions.CancelAsync(id)).Subscriptions!;
		Assert.That(cancelled.Status, Is.EqualTo(SubscriptionStatus.Cancelled));
	}

	[Test]
	public async Task InstalmentSchedule_IsCreatedReadListedUpdatedAndCancelled()
	{
		var mandateId = await CreateNewMandateAsync();
		await SimulateAsync("mandate_activated", mandateId);

		var id = Ok(await Api.InstalmentSchedules.CreateWithScheduleAsync(new InstalmentScheduleCreateWithScheduleRequest
		{
			TotalAmount = 3000,
			Currency = "GBP",
			Name = Unique("schedule"),
			Instalments = new InstalmentScheduleCreateWithScheduleRequestInstalments { Interval = 1, IntervalUnit = "monthly", StartDate = DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd") },
			Links = new InstalmentScheduleCreateWithScheduleRequestLinks { Mandate = mandateId }
		})).InstalmentSchedules!.Id!;

		Assert.That(Ok(await Api.InstalmentSchedules.GetAsync(id)).InstalmentSchedules!.Id, Is.EqualTo(id));
		Assert.That(Ok(await Api.InstalmentSchedules.ListAsync(new InstalmentSchedulesListOptions { Mandate = mandateId })).InstalmentSchedules, Is.Not.Empty);
		Ok(await Api.InstalmentSchedules.UpdateAsync(id, new InstalmentScheduleUpdateRequest { Metadata = new Dictionary<string, string> { ["tag"] = "test" } }));
		Ok(await Api.InstalmentSchedules.CancelAsync(id));
	}
}
