using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.Core.StockPrice
{
    class StockPriceProvider
    {
        private const string UrlTemplate = "https://query1.finance.yahoo.com/v7/finance/spark?symbols={0}";
        private readonly HttpClient httpClient;

        public StockPriceProvider(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<decimal> GetStockPrice(string symbol, CancellationToken cancellationToken)
        {
            var url = string.Format(UrlTemplate, symbol);
            var response = await httpClient.GetAsync(url, cancellationToken);
            var body = await response.Content.ReadAsStringAsync();
            var stockPrice = ParseStockPrice(body);

            return stockPrice;
        }

        private decimal ParseStockPrice(string respone)
        {
            dynamic? jsonResponse = JsonConvert.DeserializeObject(respone);
            if (jsonResponse is null)
            {
                throw new InvalidOperationException("Failed to load stock price");
            }
            try
            {
                string rawStockPrice = jsonResponse["spark"]["result"][0]["response"][0]["meta"]["regularMarketPrice"].Value.ToString();

                var stockPrice = decimal.Parse(rawStockPrice);
                return stockPrice;
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException("Failed to load stock price", ex);
            }
        }
    }
}
