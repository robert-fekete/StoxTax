using Common.UserInterface.Log;
using StoxTax.Core.Accounting;
using StoxTax.View.Alarms;
using StoxTax.View.Inventory.GetProfit;

namespace StoxTax.View.Inventory
{
    class InventoryItemViewModelFactory
    {
        private readonly ExchangeRateProvider exchangeRateProvider;
        private readonly StockPriceProvider stockPriceProvider;
        private readonly AddAlarmViewModel addAlarmViewModel;
        private readonly ILogger logger;

        public InventoryItemViewModelFactory(ExchangeRateProvider exchangeRateProvider,
                                             StockPriceProvider stockPriceProvider,
                                             AddAlarmViewModel addAlarmViewModel,
                                             ILogger logger)
        {
            this.exchangeRateProvider = exchangeRateProvider;
            this.stockPriceProvider = stockPriceProvider;
            this.addAlarmViewModel = addAlarmViewModel;
            this.logger = logger;
        }

        public InventoryItemViewModel Create(InventoryItem inventoryItem)
        {
            return new InventoryItemViewModel(inventoryItem,
                                              stockPriceProvider,
                                              exchangeRateProvider,
                                              addAlarmViewModel,
                                              logger);
        }
    }
}
