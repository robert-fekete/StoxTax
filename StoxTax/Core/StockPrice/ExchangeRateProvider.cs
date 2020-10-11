using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.Core.StockPrice
{
    class ExchangeRateProvider
    {
        private readonly string UrlTemplate = "https://www.currency.me.uk/remote/ER-CCCS2-AJAX.php?ConvertFrom={0}&ConvertTo={1}&amount={2}";
        private readonly HttpClient httpClient;

        public ExchangeRateProvider(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<decimal> GetExchangeRateAsync(string sourceCurrency, string targetCurrency, CancellationToken cancellationToken)
        {
            var url = GetUrl(sourceCurrency, targetCurrency, 1M);

            var response = await httpClient.GetAsync(url, cancellationToken);
            var rawExchangeRate = await response.Content.ReadAsStringAsync();
            var exchangeRate = decimal.Parse(rawExchangeRate, CultureInfo.InvariantCulture);
            return exchangeRate;
        }

        private string GetUrl(string sourceCurrency, string targetCurrency, decimal amount)
        {
            return string.Format(UrlTemplate, sourceCurrency, targetCurrency, amount);
        }
    }
}
