using Common.UserInterface.Utils;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace StoxTax.View.Inventory.GetProfit
{
    internal class GetProfitViewModel : DependencyObject, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private const string HomeCurrency = "DKK";
        private readonly ExchangeRateProvider exchangeRateProvider;
        private readonly StockPriceProvider stockPriceProvider;
        private readonly InventoryItem inventoryItem;
        private decimal exchangeRate = 1M;
        private int currentAmount;

        public GetProfitViewModel(ExchangeRateProvider exchangeRateProvider, 
                                 StockPriceProvider stockPriceProvider,
                                 InventoryItem inventoryItem)
        {
            this.exchangeRateProvider = exchangeRateProvider;
            this.stockPriceProvider = stockPriceProvider;
            this.inventoryItem = inventoryItem;
            LoadedCommand = new CustomCommand(OnLoadedAsync, null);
        }

        public ICommand LoadedCommand { get; }
        public int Amount => inventoryItem.Amount;
        public string OriginalCurrency => inventoryItem.StockPrice.Currency;
        public decimal StockPriceOriginalCurrency => inventoryItem.StockPrice.ValueOriginalCurrency;
        public decimal TotalPrice => (exchangeRate * CurrentStockPrice - inventoryItem.StockPrice.Value) * CurrentAmount;
        public decimal CurrentStockPrice { get; set; }
        public bool IsLoaded { get; set; }

        public int CurrentAmount
        {
            get => currentAmount;
            set
            {
                currentAmount = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentAmount)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TotalPrice)));
            }
        }

        private async Task OnLoadedAsync(object arg)
        {
            CurrentAmount = 0;
            if (IsLoaded)
            {
                return;
            }

            exchangeRate = await exchangeRateProvider.GetExchangeRateAsync(inventoryItem.StockPrice.Currency, HomeCurrency);
            CurrentStockPrice = await stockPriceProvider.GetStockPrice(inventoryItem.Symbol);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentStockPrice)));

            IsLoaded = true;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsLoaded)));
        }
    }
}
