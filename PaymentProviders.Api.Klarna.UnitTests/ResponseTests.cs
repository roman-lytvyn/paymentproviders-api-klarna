using System.Net;
using System.Text;
using PaymentProviders.Api.Klarna.Models;

namespace PaymentProviders.Api.Klarna.UnitTests;

public class ResponseTests
{
	[Test]
	public async Task Session_is_read()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK,
			"{\"session_id\":\"session-1\",\"client_token\":\"token-1\",\"payment_method_categories\":[{\"identifier\":\"klarna\"}]}"));

		var response = await stub.Client().Sessions.CreateAsync(new SessionCreate());

		Assert.That(response.IsSuccess, Is.True, response.Error?.ToString());
		Assert.That(response.Value!.SessionId, Is.EqualTo("session-1"));
		Assert.That(response.Value.ClientToken, Is.EqualTo("token-1"));
		Assert.That(response.Value.PaymentMethodCategories, Has.Count.EqualTo(1));
	}

	[Test]
	public async Task Created_capture_is_named_by_the_headers()
	{
		var stub = new StubHandler(_ =>
		{
			var answer = new HttpResponseMessage(HttpStatusCode.Created);
			answer.Headers.Add("Capture-Id", "capture-1");
			answer.Headers.Add("Klarna-Correlation-Id", "correlation-1");
			answer.Headers.Location = new Uri("https://api.playground.klarna.com/ordermanagement/v1/orders/order-1/captures/capture-1");
			return answer;
		});

		var response = await stub.Client().Captures.CreateAsync("order-1", new CaptureObject { CapturedAmount = 100 });

		Assert.That(response.IsSuccess, Is.True);
		Assert.That(response.CaptureId, Is.EqualTo("capture-1"));
		Assert.That(response.CorrelationId, Is.EqualTo("correlation-1"));
		Assert.That(response.Location!.AbsolutePath, Does.EndWith("/captures/capture-1"));
	}

	[Test]
	public async Task Report_is_returned_as_bytes()
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
		{
			Content = new StringContent("a,b", Encoding.UTF8, "text/csv")
		});

		var response = await stub.Client().Payouts.GetReportCsvAsync("reference-1");

		Assert.That(Encoding.UTF8.GetString(response.Value!), Is.EqualTo("a,b"));
	}

	[Test]
	public async Task Error_is_returned_not_thrown()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadRequest,
			"{\"error_code\":\"BAD_VALUE\",\"error_messages\":[\"Bad value: order_amount\"],\"correlation_id\":\"correlation-1\"}"));

		var response = await stub.Client().Orders.GetAsync("order-1");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
		Assert.That(response.Error!.ErrorCode, Is.EqualTo("BAD_VALUE"));
		Assert.That(response.Error.CorrelationId, Is.EqualTo("correlation-1"));
		Assert.That(response.Error.ToString(), Is.EqualTo("BAD_VALUE Bad value: order_amount"));
	}

	[Test]
	public async Task Dispute_error_lists_the_refused_parameters()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadRequest,
			"{\"error_id\":\"error-1\",\"error_code\":\"VALIDATION_ERROR\",\"error_type\":\"INPUT_ERROR\",\"error_message\":\"Invalid input\"," +
			"\"validation_errors\":[{\"parameter\":\"size\",\"reason\":\"too large\"}]}"));

		var response = await stub.Client().Disputes.ListAsync();

		Assert.That(response.Error!.ErrorId, Is.EqualTo("error-1"));
		Assert.That(response.Error.ErrorMessage, Is.EqualTo("Invalid input"));
		Assert.That(response.Error.ValidationErrors!.Single().Parameter, Is.EqualTo("size"));
	}

	[Test]
	public async Task Page_that_is_not_json_is_an_error()
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized)
		{
			Content = new StringContent("<html>Unauthorized</html>", Encoding.UTF8, "text/html")
		});

		var response = await stub.Client().Orders.GetAsync("order-1");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error!.ErrorMessage, Does.Contain("Unauthorized"));
	}
}
