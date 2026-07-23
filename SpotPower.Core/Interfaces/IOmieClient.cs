namespace SpotPower.Core;

public interface IOmieClient
{
    Task<OmieFileDownloadResult> DownloadLatestFileAsync(CancellationToken cancellationToken);
}

public sealed class OmieFileDownloadResult
{
    public required string FileName { get; init; }
    public required string Content { get; init; }
}
