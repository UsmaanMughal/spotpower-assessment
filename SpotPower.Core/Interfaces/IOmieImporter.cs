namespace SpotPower.Core;

public interface IOmieImporter
{
    Task<OmieImportResult> ImportLatestAsync(CancellationToken cancellationToken);
}

public sealed class OmieImportResult
{
    public required string FileName { get; init; }
    public int ParsedRows { get; init; }
    public int InsertedRows { get; init; }
    public int SkippedRows { get; init; }
}
