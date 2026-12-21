namespace PaymentProviders.Api.Klarna.Models;

public static class SessionResponseV1Status
{
    public const string Waiting = "WAITING";

    public const string Back = "BACK";

    public const string InProgress = "IN_PROGRESS";

    public const string ManualIdCheck = "MANUAL_ID_CHECK";

    public const string Completed = "COMPLETED";

    public const string Cancelled = "CANCELLED";

    public const string Failed = "FAILED";

    public const string Disabled = "DISABLED";

    public const string Error = "ERROR";
}
