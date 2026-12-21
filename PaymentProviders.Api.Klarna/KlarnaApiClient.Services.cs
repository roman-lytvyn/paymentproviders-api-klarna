using PaymentProviders.Api.Klarna.Services;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna;

public sealed partial class KlarnaApiClient
{
    public SessionsService Sessions { get; private set; } = null!;

    public AuthorizationsService Authorizations { get; private set; } = null!;

    public CustomerTokensService CustomerTokens { get; private set; } = null!;

    public OrdersService Orders { get; private set; } = null!;

    public CapturesService Captures { get; private set; } = null!;

    public RefundsService Refunds { get; private set; } = null!;

    public DisputesService Disputes { get; private set; } = null!;

    public PayoutsService Payouts { get; private set; } = null!;

    public TransactionsService Transactions { get; private set; } = null!;

    public HostedPaymentPagesService HostedPaymentPages { get; private set; } = null!;

    public MerchantCardsService MerchantCards { get; private set; } = null!;

    public NotificationsService Notifications { get; private set; } = null!;

    private void CreateServices(KlarnaTransport transport)
    {
        Sessions = new SessionsService(transport);
        Authorizations = new AuthorizationsService(transport);
        CustomerTokens = new CustomerTokensService(transport);
        Orders = new OrdersService(transport);
        Captures = new CapturesService(transport);
        Refunds = new RefundsService(transport);
        Disputes = new DisputesService(transport);
        Payouts = new PayoutsService(transport);
        Transactions = new TransactionsService(transport);
        HostedPaymentPages = new HostedPaymentPagesService(transport);
        MerchantCards = new MerchantCardsService(transport);
        Notifications = new NotificationsService(transport);
    }
}
