using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SpotPower.Core;

namespace SpotPower.Infrastructure;

public sealed class OmieClient : IOmieClient
{
    private readonly HttpClient _httpClient;
    private readonly OmieOptions _options;
    private readonly ILogger<OmieClient> _logger;

    public OmieClient(HttpClient httpClient, IOptions<OmieOptions> options, ILogger<OmieClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<OmieFileDownloadResult> DownloadLatestFileAsync(CancellationToken cancellationToken)
    {
        var tomorrow = DateTime.UtcNow.AddDays(1).Date;
        var today = DateTime.UtcNow.Date;

        foreach (var deliveryDate in new[] { tomorrow, today })
        {
            var fileName = BuildFileName(deliveryDate);
            var requestUri = BuildRequestUri(fileName);

            try
            {
                _logger.LogInformation("Requesting OMIE file {FileName} from {Uri}", fileName, requestUri);
                using var response = await _httpClient.GetAsync(requestUri, cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync(cancellationToken);
                    return new OmieFileDownloadResult { FileName = fileName, Content = content };
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    _logger.LogWarning("OMIE file {FileName} was not found at {Uri}", fileName, requestUri);
                    continue;
                }

                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Failed to download OMIE file {FileName} from {Uri}", fileName, requestUri);
            }
        }

        throw new InvalidOperationException("Unable to download any OMIE MARGINALPDBC file for today or tomorrow.");
    }

    private string BuildFileName(DateTime deliveryDate)
        => $"marginalpdbc_{deliveryDate:yyyyMMdd}.{_options.FileVersion}";

    private string BuildRequestUri(string fileName)
        => $"{_options.BaseUrl}?filename={Uri.EscapeDataString(fileName)}&parents=marginalpdbc";
}
