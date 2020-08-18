using StoxTax.Core.Accounting;
using StoxTax.View.Inventory.GetProfit;

namespace StoxTax.View.Inventory
{
    class InventoryItemViewModel
    {
        private readonly StockPriceProvider stockPriceProvider;
        private readonly ExchangeRateProvider exchangeRateProvider;

        public InventoryItemViewModel(InventoryItem data, StockPriceProvider stockPriceProvider, ExchangeRateProvider exchangeRateProvider)
        {
            Data = data;
            this.stockPriceProvider = stockPriceProvider;
            this.exchangeRateProvider = exchangeRateProvider;
        }

        public InventoryItem Data { get; }
        public GetProfitViewModel GetProfitViewModel => new GetProfitViewModel(exchangeRateProvider, stockPriceProvider, Data);
    }
}
