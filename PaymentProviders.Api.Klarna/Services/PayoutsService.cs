using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Services;

public sealed partial class PayoutsService
{
    private readonly KlarnaTransport _transport;

    internal PayoutsService(KlarnaTransport transport) => _transport = transport;

    /// <summary>Payout summary.</summary>
    public Task<KlarnaResponse<List<PayoutSummary>>> GetSummaryAsync(string startDate, string endDate, PayoutsGetSummaryOptions? options = null, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.GetSummary(KlarnaQuery.From(options?.ToQuery()).Add("start_date", startDate).Add("end_date", endDate).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Payout details.</summary>
    public Task<KlarnaResponse<Payout>> GetAsync(string paymentReference, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.Get(paymentReference, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List all payouts.</summary>
    public Task<KlarnaResponse<PayoutCollection>> ListAsync(PayoutsListOptions? options = null, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.List(KlarnaQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get a payouts summary (CSV).</summary>
    public Task<KlarnaResponse<byte[]>> GetReportCsvAsync(string paymentReference, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendBytesAsync(_transport.PayoutsApi.GetReportCsv(KlarnaQuery.From(null).Add("payment_reference", paymentReference).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get a payouts summary (PDF).</summary>
    public Task<KlarnaResponse<byte[]>> GetReportPdfAsync(string paymentReference, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendBytesAsync(_transport.PayoutsApi.GetReportPdf(KlarnaQuery.From(null).Add("payment_reference", paymentReference).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get a payouts summary with transactions (CSV).</summary>
    public Task<KlarnaResponse<byte[]>> GetSummaryReportCsvAsync(string startDate, string endDate, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendBytesAsync(_transport.PayoutsApi.GetSummaryReportCsv(KlarnaQuery.From(null).Add("start_date", startDate).Add("end_date", endDate).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get a payouts summary with transactions (PDF).</summary>
    public Task<KlarnaResponse<byte[]>> GetSummaryReportPdfAsync(string startDate, string endDate, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendBytesAsync(_transport.PayoutsApi.GetSummaryReportPdf(KlarnaQuery.From(null).Add("start_date", startDate).Add("end_date", endDate).Values, _transport.Headers(requestOptions), cancellationToken));
}
