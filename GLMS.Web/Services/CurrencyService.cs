using Newtonsoft.Json.Linq;

namespace GLMS.Web.Services
{
    public class CurrencyService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CurrencyService> _logger;

        public CurrencyService(HttpClient httpClient, ILogger<CurrencyService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<decimal> GetUsdToZarRateAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(
                    "https://api.exchangerate-api.com/v4/latest/USD");

                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var data = JObject.Parse(json);

                var rate = data["rates"]?["ZAR"]?.Value<decimal>();
                return rate ?? 18.5m; // fallback rate
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch exchange rate, using fallback.");
                return 18.5m; // fallback if API is down
            }
        }

        public decimal ConvertUsdToZar(decimal usdAmount, decimal rate)
        {
            return Math.Round(usdAmount * rate, 2);
        }
    }
}