using PaymentProviders.Api.Klarna.Models;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class MerchantCardsService
{
	/// <summary>Get a card settlement.</summary>
	/// <param name="settlementId">Identifier of the settlement.</param>
	/// <param name="keyId">Sent as the <c>KeyId</c> header: identifier of the key the card data is encrypted with.</param>
	public Task<KlarnaResponse<SettlementResponse>> GetSettlementAsync(string settlementId, string keyId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		ReadSettlementAsync($"merchantcard/v3/settlements/{Uri.EscapeDataString(settlementId)}", keyId, requestOptions, cancellationToken);

	/// <summary>Get the card settlement of an order.</summary>
	/// <param name="orderId">Identifier of the order.</param>
	/// <param name="keyId">Sent as the <c>KeyId</c> header: identifier of the key the card data is encrypted with.</param>
	public Task<KlarnaResponse<SettlementResponse>> GetSettlementByOrderAsync(string orderId, string keyId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		ReadSettlementAsync($"merchantcard/v3/settlements/order/{Uri.EscapeDataString(orderId)}", keyId, requestOptions, cancellationToken);

	private Task<KlarnaResponse<SettlementResponse>> ReadSettlementAsync(string path, string keyId, KlarnaRequestOptions? requestOptions, CancellationToken cancellationToken)
	{
		if (keyId == null)
			throw new ArgumentNullException(nameof(keyId));

		var message = new HttpRequestMessage(HttpMethod.Get, path);
		message.Headers.TryAddWithoutValidation("KeyId", keyId);
		return _transport.SendRequestAsync<SettlementResponse>("default", message, requestOptions, cancellationToken);
	}
}
