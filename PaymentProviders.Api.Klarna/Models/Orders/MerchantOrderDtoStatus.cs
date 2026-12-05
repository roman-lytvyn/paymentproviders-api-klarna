namespace PaymentProviders.Api.Klarna.Models;

public static class MerchantOrderDtoStatus
{
    public const string Authorized = "AUTHORIZED";

    public const string PartCaptured = "PART_CAPTURED";

    public const string Captured = "CAPTURED";

    public const string Cancelled = "CANCELLED";

    public const string Expired = "EXPIRED";

    public const string Closed = "CLOSED";
}
