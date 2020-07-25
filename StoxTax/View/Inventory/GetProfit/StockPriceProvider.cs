using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace StoxTax.View.Inventory.GetProfit
{
    class StockPriceProvider
    {
        private const string UrlTemplate = "https://query1.finance.yahoo.com/v7/finance/spark?symbols={0}";
        private readonly HttpClient httpClient;

        public StockPriceProvider(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<decimal> GetStockPrice(string symbol)
        {
            var url = string.Format(UrlTemplate, symbol);
            var respone = await httpClient.GetStringAsync(url);
            var stockPrice = ParseStockPrice(respone);

            return stockPrice;
        }

        private decimal ParseStockPrice(string respone)
        {
            dynamic? jsonResponse = JsonConvert.DeserializeObject(respone);
            if (jsonResponse is null)
            {
                throw new InvalidOperationException("Failed to load stock price");
            }
            string rawStockPrice = jsonResponse["spark"]["result"][0]["response"][0]["meta"]["regularMarketPrice"].Value.ToString();

            var stockPrice = decimal.Parse(rawStockPrice);
            return stockPrice;
        }
    }
}
