using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SpotPower.Core;

namespace SpotPower.Infrastructure;

public sealed class OmieImporter : IOmieImporter
{
    private readonly SpotPowerDbContext _dbContext;
    private readonly IOmieClient _omieClient;
    private readonly IOmieParser _omieParser;
    private readonly ILogger<OmieImporter> _logger;

    public OmieImporter(SpotPowerDbContext dbContext, IOmieClient omieClient, IOmieParser omieParser, ILogger<OmieImporter> logger)
    {
        _dbContext = dbContext;
        _omieClient = omieClient;
        _omieParser = omieParser;
        _logger = logger;
    }

    public async Task<OmieImportResult> ImportLatestAsync(CancellationToken cancellationToken)
    {
        var downloadResult = await _omieClient.DownloadLatestFileAsync(cancellationToken);
        var parsedRows = _omieParser.Parse(downloadResult.Content, downloadResult.FileName);

        _logger.LogInformation("Downloaded OMIE file {FileName}; parsed {Count} rows", downloadResult.FileName, parsedRows.Count);

        var insertedRows = 0;
        var skippedRows = 0;

        foreach (var row in parsedRows)
        {
            var existing = await _dbContext.AuctionResults.AsNoTracking()
                .FirstOrDefaultAsync(result => result.DeliveryDate == row.DeliveryDate && result.Period == row.Period, cancellationToken);

            if (existing is not null)
            {
                skippedRows++;
                continue;
            }

            try
            {
                _dbContext.AuctionResults.Add(row);
                await _dbContext.SaveChangesAsync(cancellationToken);
                insertedRows++;
            }
            catch (DbUpdateException ex) when (ex.InnerException is not null && ex.InnerException.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
            {
                skippedRows++;
                _logger.LogWarning(ex, "Skipped duplicate OMIE row for {DeliveryDate}/{Period} while importing {FileName}", row.DeliveryDate, row.Period, downloadResult.FileName);
            }
        }

        return new OmieImportResult
        {
            FileName = downloadResult.FileName,
            ParsedRows = parsedRows.Count,
            InsertedRows = insertedRows,
            SkippedRows = skippedRows
        };
    }
}
