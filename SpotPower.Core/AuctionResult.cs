namespace SpotPower.Core;

public class AuctionResult
{
    public int Id { get; set; }
    public DateOnly DeliveryDate { get; set; }
    public string Period { get; set; } = string.Empty;
    public decimal SpainPrice { get; set; }
    public decimal PortugalPrice { get; set; }
    public string SourceFileName { get; set; } = string.Empty;
    public DateTime ImportedAtUtc { get; set; }
}
