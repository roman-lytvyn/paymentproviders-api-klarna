namespace PaymentProviders.Api.Klarna.Models;

public static class PaymentDisputeRepresentmentState
{
    public const string EvidenceRequested = "EVIDENCE_REQUESTED";

    public const string EvidenceReceived = "EVIDENCE_RECEIVED";

    public const string EvidenceRequestExpired = "EVIDENCE_REQUEST_EXPIRED";

    public const string EvidenceWaived = "EVIDENCE_WAIVED";

    public const string RepresentmentAutomaticallyRejected = "REPRESENTMENT_AUTOMATICALLY_REJECTED";
}
