using Microsoft.EntityFrameworkCore;
using SpotPower.Core;

namespace SpotPower.Infrastructure;

public sealed class AuctionResultQueryService : IAuctionResultQueryService
{
    private readonly SpotPowerDbContext _dbContext;

    public AuctionResultQueryService(SpotPowerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<AuctionResult>> GetResultsAsync(DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken)
    {
        var query = _dbContext.AuctionResults.AsQueryable();

        if (fromDate.HasValue)
        {
            query = query.Where(r => r.DeliveryDate >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(r => r.DeliveryDate <= toDate.Value);
        }

        // Execute the query against the database to get results into memory
        var results = await query
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        // Sort in memory using numeric Period parsing
        return results
            .OrderBy(r => r.DeliveryDate)
            .ThenBy(r => int.TryParse(r.Period, out var period) ? period : int.MaxValue)
            .ToList();
    }
}
