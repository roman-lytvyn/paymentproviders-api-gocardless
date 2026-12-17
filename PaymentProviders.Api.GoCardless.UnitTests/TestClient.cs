namespace PaymentProviders.Api.GoCardless.UnitTests;

public static class TestClient
{
	public static GoCardlessApiClient Client(this StubHandler stub) =>
		new(new GoCardlessApiSettings { AccessToken = "test-token" }, innerHandler: stub);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.Headers.Authorization!.ToString(), Is.EqualTo("Bearer test-token"));
		Assert.That(request.Headers.GetValues("GoCardless-Version"), Is.EqualTo(new[] { "2015-07-06" }));
		Assert.That(request.RequestUri!.Host, Is.EqualTo("api-sandbox.gocardless.com"));
	}
}
