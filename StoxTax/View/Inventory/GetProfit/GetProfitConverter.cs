using System;
using System.Globalization;
using System.Windows.Data;

namespace StoxTax.View.Inventory.GetProfit
{
    class GetProfitConverter : IValueConverter
    {
        private readonly ExchangeRateProvider exchangeRateProvider;
        private readonly StockPriceProvider stockPriceProvider;

        public GetProfitConverter(ExchangeRateProvider exchangeRateProvider, StockPriceProvider stockPriceProvider)
        {
            this.exchangeRateProvider = exchangeRateProvider;
            this.stockPriceProvider = stockPriceProvider;
        }

        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is InventoryItem inventoryItem)
            {
                return new GetProfitViewModel(exchangeRateProvider, stockPriceProvider, inventoryItem);
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
