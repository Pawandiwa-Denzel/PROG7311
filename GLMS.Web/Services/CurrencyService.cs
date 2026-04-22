using System.Text.Json;

namespace GLMS.Web.Services
{
    public class CurrencyService
    {
        public async Task<decimal> GetUsdToZarRate()
        {
            var client = new HttpClient();

            var response = await client.GetAsync("https://api.exchangerate-api.com/v4/latest/USD");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var data = JsonDocument.Parse(json);
            var rate = data.RootElement
                           .GetProperty("rates")
                           .GetProperty("ZAR")
                           .GetDecimal();

            return rate;
        }
    }
}
