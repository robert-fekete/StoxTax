using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;

namespace StoxTax.View.Inventory.GetProfit
{
    class ExchangeRateProvider
    {
        private readonly string UrlTemplate = "https://www.currency.me.uk/remote/ER-CCCS2-AJAX.php?ConvertFrom={0}&ConvertTo={1}&amount={2}";
        private readonly HttpClient httpClient;

        public ExchangeRateProvider(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<decimal> GetExchangeRateAsync(string sourceCurrency, string targetCurrency)
        {
            var url = GetUrl(sourceCurrency, targetCurrency, 1M);

            var rawExchangeRate = await httpClient.GetStringAsync(url);
            var exchangeRate = decimal.Parse(rawExchangeRate, CultureInfo.InvariantCulture);
            return exchangeRate;
        }

        private string GetUrl(string sourceCurrency, string targetCurrency, decimal amount)
        {
            return string.Format(UrlTemplate, sourceCurrency, targetCurrency, amount);
        }
    }
}
