using System.Globalization;
using Microsoft.Extensions.Logging;
using SpotPower.Core;

namespace SpotPower.Infrastructure;

public sealed class OmieParser : IOmieParser
{
    private readonly ILogger<OmieParser> _logger;

    public OmieParser(ILogger<OmieParser> logger)
    {
        _logger = logger;
    }

    public IReadOnlyList<AuctionResult> Parse(string content, string sourceFileName)
    {
        var results = new List<AuctionResult>();
        if (string.IsNullOrWhiteSpace(content))
        {
            return results;
        }

        var lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        foreach (var rawLine in lines)
        {
            var line = rawLine?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (line.StartsWith("Year;Month;Day;Period;MarginalPT;MarginalES;", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (line.StartsWith("*", StringComparison.Ordinal))
            {
                break;
            }

            var parts = line.Split(';');
            if (parts.Length < 6)
            {
                _logger.LogWarning("Skipping malformed OMIE row in {FileName}: {Line}", sourceFileName, line);
                continue;
            }

            if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var year) ||
                !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var month) ||
                !int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var day) ||
                !int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var period) ||
                !decimal.TryParse(parts[4], NumberStyles.Number, CultureInfo.InvariantCulture, out var portugalPrice) ||
                !decimal.TryParse(parts[5], NumberStyles.Number, CultureInfo.InvariantCulture, out var spainPrice))
            {
                _logger.LogWarning("Skipping unparsable OMIE row in {FileName}: {Line}", sourceFileName, line);
                continue;
            }

            if (period < 1 || period > 100)
            {
                _logger.LogWarning("Skipping out-of-range period {Period} in {FileName}", period, sourceFileName);
                continue;
            }

            var deliveryDate = new DateOnly(year, month, day);
            results.Add(new AuctionResult
            {
                DeliveryDate = deliveryDate,
                Period = period.ToString(CultureInfo.InvariantCulture),
                PortugalPrice = portugalPrice,
                SpainPrice = spainPrice,
                SourceFileName = sourceFileName,
                ImportedAtUtc = DateTime.UtcNow
            });
        }

        return results;
    }
}
