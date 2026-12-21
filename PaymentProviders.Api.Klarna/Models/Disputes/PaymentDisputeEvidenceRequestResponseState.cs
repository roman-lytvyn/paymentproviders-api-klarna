namespace PaymentProviders.Api.Klarna.Models;

public static class PaymentDisputeEvidenceRequestResponseState
{
    public const string Initiated = "INITIATED";

    public const string Representment = "REPRESENTMENT";

    public const string PreArbitration = "PRE_ARBITRATION";

    public const string Arbitration = "ARBITRATION";

    public const string Closed = "CLOSED";
}
