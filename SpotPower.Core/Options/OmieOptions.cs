namespace SpotPower.Core;

public class OmieOptions
{
    public const string SectionName = "Omie";

    public string BaseUrl { get; set; } = "https://www.omie.es/en/file-download";
    public string FileVersion { get; set; } = "1";
    public int TimeoutSeconds { get; set; } = 30;
}
