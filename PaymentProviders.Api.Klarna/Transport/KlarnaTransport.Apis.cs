using System;
using System.Net.Http;
using PaymentProviders.Api.Klarna.Services.Api;
using Refit;

namespace PaymentProviders.Api.Klarna.Transport;

internal sealed partial class KlarnaTransport
{
    internal IKlarnaSessionsApi SessionsApi { get; private set; } = null!;
    internal IKlarnaAuthorizationsApi AuthorizationsApi { get; private set; } = null!;
    internal IKlarnaCustomerTokensApi CustomerTokensApi { get; private set; } = null!;
    internal IKlarnaOrdersApi OrdersApi { get; private set; } = null!;
    internal IKlarnaCapturesApi CapturesApi { get; private set; } = null!;
    internal IKlarnaRefundsApi RefundsApi { get; private set; } = null!;
    internal IKlarnaDisputesApi DisputesApi { get; private set; } = null!;
    internal IKlarnaPayoutsApi PayoutsApi { get; private set; } = null!;
    internal IKlarnaTransactionsApi TransactionsApi { get; private set; } = null!;
    internal IKlarnaHostedPaymentPagesApi HostedPaymentPagesApi { get; private set; } = null!;
    internal IKlarnaMerchantCardsApi MerchantCardsApi { get; private set; } = null!;

    private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
    {
        SessionsApi = RestService.For<IKlarnaSessionsApi>(client("default"), refitSettings);
        AuthorizationsApi = RestService.For<IKlarnaAuthorizationsApi>(client("default"), refitSettings);
        CustomerTokensApi = RestService.For<IKlarnaCustomerTokensApi>(client("default"), refitSettings);
        OrdersApi = RestService.For<IKlarnaOrdersApi>(client("default"), refitSettings);
        CapturesApi = RestService.For<IKlarnaCapturesApi>(client("default"), refitSettings);
        RefundsApi = RestService.For<IKlarnaRefundsApi>(client("default"), refitSettings);
        DisputesApi = RestService.For<IKlarnaDisputesApi>(client("default"), refitSettings);
        PayoutsApi = RestService.For<IKlarnaPayoutsApi>(client("default"), refitSettings);
        TransactionsApi = RestService.For<IKlarnaTransactionsApi>(client("default"), refitSettings);
        HostedPaymentPagesApi = RestService.For<IKlarnaHostedPaymentPagesApi>(client("default"), refitSettings);
        MerchantCardsApi = RestService.For<IKlarnaMerchantCardsApi>(client("default"), refitSettings);
    }
}
