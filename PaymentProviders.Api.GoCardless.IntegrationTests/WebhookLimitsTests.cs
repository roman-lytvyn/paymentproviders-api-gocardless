namespace PaymentProviders.Api.GoCardless.IntegrationTests;

public class WebhookLimitsTests
{
	[Test]
	public void EveryActionOfTheLibraryIsDeliveredOrHasAReason()
	{
		var covered = WebhookLimits.Delivered.Concat(WebhookLimits.Reasons.Keys);
		Assert.That(WebhookLimits.LibraryActions().Where(action => !covered.Contains(action)), Is.Empty);
	}

	[Test]
	public void NoActionIsBothDeliveredAndLimited()
	{
		Assert.That(WebhookLimits.Delivered.Where(WebhookLimits.Reasons.ContainsKey), Is.Empty);
	}
}
