namespace SpotPower.Core;

public interface IAuctionResultQueryService
{
    Task<IReadOnlyList<AuctionResult>> GetResultsAsync(DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken);
}
