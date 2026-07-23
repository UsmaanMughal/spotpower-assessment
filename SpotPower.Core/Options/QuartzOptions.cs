namespace SpotPower.Core;

public class QuartzOptions
{
    public const string SectionName = "Quartz";

    public int IntervalMinutes { get; set; } = 60;
}
