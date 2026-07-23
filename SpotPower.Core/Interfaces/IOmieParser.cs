namespace SpotPower.Core;

public interface IOmieParser
{
    IReadOnlyList<AuctionResult> Parse(string content, string sourceFileName);
}
