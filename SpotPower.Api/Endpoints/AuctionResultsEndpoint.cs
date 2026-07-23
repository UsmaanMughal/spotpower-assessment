using System.Globalization;
using SpotPower.Core;

namespace SpotPower.Api.Endpoints;

public sealed class AuctionResultsEndpoint
{
    private readonly IAuctionResultQueryService _queryService;
    private readonly ILogger<AuctionResultsEndpoint> _logger;

    public AuctionResultsEndpoint(IAuctionResultQueryService queryService, ILogger<AuctionResultsEndpoint> logger)
    {
        _queryService = queryService;
        _logger = logger;
    }

    public async Task<IResult> GetAuctionResults(
        DateOnly? from,
        DateOnly? to,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Getting auction results from {From} to {To}", from, to);
            var results = await _queryService.GetResultsAsync(from, to, cancellationToken);

            var acceptHeader = httpContext.Request.Headers["Accept"].ToString();

            if (acceptHeader.Contains("text/plain", StringComparison.OrdinalIgnoreCase))
            {
                return Results.Ok(FormatAsCsv(results));
            }

            return Results.Ok(FormatAsJson(results));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving auction results");
            return Results.StatusCode(500);
        }
    }

    private object FormatAsJson(IReadOnlyList<AuctionResult> results)
    {
        return results.Select(r => new
        {
            timestamp = GetCetTimestamp(r.DeliveryDate, int.Parse(r.Period)),
            period = int.Parse(r.Period),
            priceEurPerMwh = r.SpainPrice
        }).ToList();
    }

    private string FormatAsCsv(IReadOnlyList<AuctionResult> results)
    {
        var lines = new List<string> { "timestamp;period;priceEurPerMwh" };

        foreach (var r in results)
        {
            var timestamp = GetCetTimestamp(r.DeliveryDate, int.Parse(r.Period));
            lines.Add($"{timestamp};{r.Period};{r.SpainPrice.ToString(CultureInfo.InvariantCulture)}");
        }

        return string.Join("\n", lines);
    }

    private string GetCetTimestamp(DateOnly deliveryDate, int period)
    {
        // Period 1 = 00:00, Period 2 = 01:00, ..., Period 24 = 23:00
        var hourOfDay = (period - 1) % 24;
        var dayOffset = (period - 1) / 24;

        var dateTime = deliveryDate.AddDays(dayOffset).ToDateTime(new TimeOnly(hourOfDay, 0, 0), DateTimeKind.Unspecified);

        // Convert to CET/CEST (Europe/Madrid timezone)
        var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
        var utcDateTime = TimeZoneInfo.ConvertTimeToUtc(dateTime, timeZoneInfo);
        var cetDateTime = TimeZoneInfo.ConvertTime(utcDateTime, timeZoneInfo);

        // Format with timezone offset
        var offset = timeZoneInfo.GetUtcOffset(cetDateTime);
        var offsetString = $"{offset.Hours:+00;-00}:{offset.Minutes:00}";
        return $"{cetDateTime:yyyy-MM-ddTHH:mm:ss}{offsetString}";
    }
}
