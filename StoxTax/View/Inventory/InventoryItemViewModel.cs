using Common.UserInterface.Log;
using Common.UserInterface.Utils;
using StoxTax.Core.Accounting;
using StoxTax.View.Alarms;
using StoxTax.View.Inventory.GetProfit;
using System.Threading.Tasks;
using System.Windows.Input;

namespace StoxTax.View.Inventory
{
    class InventoryItemViewModel
    {
        private readonly StockPriceProvider stockPriceProvider;
        private readonly ExchangeRateProvider exchangeRateProvider;
        private readonly AddAlarmViewModel addAlarmViewModel;

        public InventoryItemViewModel(InventoryItem data,
                                      StockPriceProvider stockPriceProvider,
                                      ExchangeRateProvider exchangeRateProvider,
                                      AddAlarmViewModel addAlarmViewModel,
                                      ILogger logger)
        {
            Data = data;
            this.stockPriceProvider = stockPriceProvider;
            this.exchangeRateProvider = exchangeRateProvider;
            this.addAlarmViewModel = addAlarmViewModel;
            AddAlarmCommand = new CustomCommand(AddAlarmAsync, logger);
        }

        public InventoryItem Data { get; }
        public ICommand AddAlarmCommand { get; }
        public GetProfitViewModel GetProfitViewModel => new GetProfitViewModel(exchangeRateProvider, stockPriceProvider, Data);
        public AlarmViewModel Alarm => new AlarmViewModel()
        {
            Currency = Data.StockPrice.Currency,
            Name = Data.Name,
            Symbol = Data.Symbol
        };

        private async Task AddAlarmAsync(object arg)
        {
            if (!(arg is AlarmViewModel alarm))
            {
                return;
            }

            await addAlarmViewModel.AddAlarmAsync(alarm);
        }
    }
}
