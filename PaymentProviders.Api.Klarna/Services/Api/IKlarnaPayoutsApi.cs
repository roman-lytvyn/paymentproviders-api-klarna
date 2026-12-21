using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using Refit;

namespace PaymentProviders.Api.Klarna.Services.Api;

internal interface IKlarnaPayoutsApi
{
    [Get("/settlements/v1/payouts/summary")]
    Task<ApiResponse<List<PayoutSummary>>> GetSummary([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/settlements/v1/payouts/{paymentReference}")]
    Task<ApiResponse<Payout>> Get(string paymentReference, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/settlements/v1/payouts")]
    Task<ApiResponse<PayoutCollection>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/settlements/v1/reports/payout-with-transactions")]
    Task<ApiResponse<HttpContent>> GetReportCsv([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/settlements/v1/reports/payout")]
    Task<ApiResponse<HttpContent>> GetReportPdf([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/settlements/v1/reports/payouts-summary-with-transactions")]
    Task<ApiResponse<HttpContent>> GetSummaryReportCsv([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/settlements/v1/reports/payouts-summary")]
    Task<ApiResponse<HttpContent>> GetSummaryReportPdf([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
