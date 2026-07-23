namespace SpotPower.Web.Services;

public sealed class AuctionResultsApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AuctionResultsApiService> _logger;

    public AuctionResultsApiService(IHttpClientFactory httpClientFactory, ILogger<AuctionResultsApiService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<List<AuctionResultDto>> GetAuctionResultsAsync(DateOnly? from, DateOnly? to)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("SpotPowerApi");
            var query = "/api/auction-results?";
            
            if (from.HasValue)
            {
                query += $"from={from.Value:yyyy-MM-dd}&";
            }
            
            if (to.HasValue)
            {
                query += $"to={to.Value:yyyy-MM-dd}&";
            }

            query = query.TrimEnd('&');

            var request = new HttpRequestMessage(HttpMethod.Get, query);
            request.Headers.Add("Accept", "application/json");

            var response = await client.SendAsync(request);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("API returned status code {StatusCode}", response.StatusCode);
                throw new Exception($"API error: {response.StatusCode}");
            }

            var json = await response.Content.ReadAsStringAsync();
            var results = System.Text.Json.JsonSerializer.Deserialize<List<AuctionResultDto>>(json, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return results ?? new List<AuctionResultDto>();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to get auction results");
            throw;
        }
    }
}

public sealed class AuctionResultDto
{
    public string Timestamp { get; set; } = string.Empty;
    public int Period { get; set; }
    public decimal PriceEurPerMwh { get; set; }
}
