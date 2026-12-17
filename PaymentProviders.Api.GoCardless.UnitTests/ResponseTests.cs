using System.Net;

namespace PaymentProviders.Api.GoCardless.UnitTests;

public class ResponseTests
{
	[Test]
	public async Task ReadsTheResource()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK,
			"""
			{"payments":{"id":"PM123","amount":1000,"currency":"GBP","status":"pending_submission",
			 "created_at":"2026-01-02T03:04:05.000Z","links":{"mandate":"MD123"}}}
			"""));

		var response = await stub.Client().Payments.GetAsync("PM123");

		Assert.That(response.IsSuccess, Is.True);
		Assert.That(response.Value!.Payments!.Id, Is.EqualTo("PM123"));
		Assert.That(response.Value.Payments.Amount, Is.EqualTo(1000));
		Assert.That(response.Value.Payments.Links!.Mandate, Is.EqualTo("MD123"));
	}

	[Test]
	public async Task ReadsAPageOfAList()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK,
			"""{"payments":[{"id":"PM123"}],"meta":{"cursors":{"before":null,"after":"PM123"},"limit":50}}"""));

		var response = await stub.Client().Payments.ListAsync();

		Assert.That(response.Value!.Payments, Has.Count.EqualTo(1));
		Assert.That(response.Value.Meta!.Cursors!.After, Is.EqualTo("PM123"));
	}

	[Test]
	public async Task ReportsTheErrorWithoutThrowing()
	{
		var stub = new StubHandler(_ => StubHandler.Json((HttpStatusCode)422,
			"""
			{"error":{"message":"Validation failed","type":"validation_failed","code":422,"request_id":"req-1",
			 "documentation_url":"https://developer.gocardless.com/#validation_failed",
			 "errors":[{"field":"amount","message":"is required","request_pointer":"/payments/amount"}]}}
			"""));

		var response = await stub.Client().Payments.GetAsync("PM123");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Value, Is.Null);
		Assert.That(response.Error!.Type, Is.EqualTo("validation_failed"));
		Assert.That(response.Error.Code, Is.EqualTo(422));
		Assert.That(response.Error.RequestId, Is.EqualTo("req-1"));
		Assert.That(response.Error.Errors[0].RequestPointer, Is.EqualTo("/payments/amount"));
		Assert.That(response.Error.ToString(), Is.EqualTo("validation_failed Validation failed amount is required"));
	}

	[Test]
	public async Task NamesTheResourceThatAlreadyExists()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.Conflict,
			"""
			{"error":{"message":"A resource has already been created with this idempotency key","type":"invalid_state","code":409,
			 "errors":[{"reason":"idempotent_creation_conflict","links":{"conflicting_resource_id":"PM123"}}]}}
			"""));

		var response = await stub.Client().Payments.CreateAsync();

		Assert.That(response.Error!.ConflictingResourceId, Is.EqualTo("PM123"));
	}

	[Test]
	public async Task KeepsTheTextOfAnErrorThatIsOnlyText()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.Unauthorized, """{"error":"access denied"}"""));

		var response = await stub.Client().Payments.GetAsync("PM123");

		Assert.That(response.Error!.Message, Is.EqualTo("access denied"));
		Assert.That(response.Error.ConflictingResourceId, Is.Null);
	}

	[Test]
	public async Task KeepsTheTextOfAnUnexpectedError()
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.BadGateway) { Content = new StringContent("upstream") });

		var response = await stub.Client().Payments.GetAsync("PM123");

		Assert.That(response.Error!.Message, Is.EqualTo("upstream"));
	}
}
