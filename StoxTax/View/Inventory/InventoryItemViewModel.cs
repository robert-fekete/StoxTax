using Common.Primitives.Log;
using Common.UserInterface.Utils;
using StoxTax.Core.Accounting;
using StoxTax.Core.StockPrice;
using StoxTax.View.Alarms;
using StoxTax.View.Inventory.GetProfit;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace StoxTax.View.Inventory
{
    class InventoryItemViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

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
            AddAlarmSuccessCommand = new CustomCommand(AddAlarmSuccessAsync, logger);
            AddAlarmFailureCommand = new CustomCommand(AddAlarmFailureAsync, logger);
        }

        public InventoryItem Data { get; }
        public ICommand AddAlarmSuccessCommand { get; }
        public ICommand AddAlarmFailureCommand { get; }
        public GetProfitViewModel GetProfitViewModel => new GetProfitViewModel(exchangeRateProvider, stockPriceProvider, Data);
        public AlarmViewModel Alarm => new AlarmViewModel()
            {
                Currency = Data.StockPrice.Currency,
                Name = Data.Name,
                StockSymbol = Data.Symbol
            };

        private async Task AddAlarmSuccessAsync(object arg)
        {
            if (!(arg is AlarmViewModel alarm))
            {
                return;
            }

            await addAlarmViewModel.AddAlarmAsync(alarm);
            ResetAlarm();
        }

        private Task AddAlarmFailureAsync(object arg)
        {
            ResetAlarm();
            return Task.CompletedTask;
        }

        private void ResetAlarm()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Alarm)));
        }
    }
}
