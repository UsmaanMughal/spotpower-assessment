using Microsoft.Extensions.Options;
using Quartz;
using SpotPower.Core;

namespace SpotPower.Api;

public sealed class OmieImportJob : IJob
{
    private readonly IOmieImporter _omieImporter;
    private readonly ILogger<OmieImportJob> _logger;

    public OmieImportJob(IOmieImporter omieImporter, ILogger<OmieImportJob> logger)
    {
        _omieImporter = omieImporter;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        await ExecuteAsync(context.CancellationToken);
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting OMIE import job");
        var result = await _omieImporter.ImportLatestAsync(cancellationToken);
        _logger.LogInformation(
            "OMIE import completed for {FileName}: parsed={ParsedRows}, inserted={InsertedRows}, skipped={SkippedRows}",
            result.FileName,
            result.ParsedRows,
            result.InsertedRows,
            result.SkippedRows);
    }
}
