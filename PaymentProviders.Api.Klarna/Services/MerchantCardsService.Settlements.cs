using PaymentProviders.Api.Klarna.Models;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class MerchantCardsService
{
	/// <summary>Get a card settlement.</summary>
	/// <param name="settlementId">Identifier of the settlement.</param>
	/// <param name="keyId">Sent as the <c>KeyId</c> header: identifier of the key the card data is encrypted with.</param>
	public Task<KlarnaResponse<SettlementResponse>> GetSettlementAsync(string settlementId, string keyId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
	{
		if (keyId == null)
			throw new ArgumentNullException(nameof(keyId));

		return _transport.SendAsync(_transport.MerchantCardsApi.GetSettlement(settlementId, keyId, _transport.Headers(requestOptions), cancellationToken));
	}

	/// <summary>Get the card settlement of an order.</summary>
	/// <param name="orderId">Identifier of the order.</param>
	/// <param name="keyId">Sent as the <c>KeyId</c> header: identifier of the key the card data is encrypted with.</param>
	public Task<KlarnaResponse<SettlementResponse>> GetSettlementByOrderAsync(string orderId, string keyId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
	{
		if (keyId == null)
			throw new ArgumentNullException(nameof(keyId));

		return _transport.SendAsync(_transport.MerchantCardsApi.GetSettlementByOrder(orderId, keyId, _transport.Headers(requestOptions), cancellationToken));
	}
}
