using StoxTax.Core.Accounting;
using StoxTax.View.Inventory.GetProfit;

namespace StoxTax.View.Inventory
{
    class InventoryItemViewModelFactory
    {
        private readonly ExchangeRateProvider exchangeRateProvider;
        private readonly StockPriceProvider stockPriceProvider;

        public InventoryItemViewModelFactory(ExchangeRateProvider exchangeRateProvider, StockPriceProvider stockPriceProvider)
        {
            this.exchangeRateProvider = exchangeRateProvider;
            this.stockPriceProvider = stockPriceProvider;
        }

        public InventoryItemViewModel Create(InventoryItem inventoryItem)
        {
            return new InventoryItemViewModel(inventoryItem, stockPriceProvider, exchangeRateProvider);
        }
    }
}
