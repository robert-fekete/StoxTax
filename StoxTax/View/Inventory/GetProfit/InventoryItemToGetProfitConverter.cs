using StoxTax.Core.Accounting;
using StoxTax.Core.StockPrice;
using System;
using System.Globalization;
using System.Windows.Data;

namespace StoxTax.View.Inventory.GetProfit
{
    class InventoryItemToGetProfitConverter : IMultiValueConverter
    {
        public object? Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] is InventoryItem inventoryItem &&
                values[1] is StockPriceProvider stockPriceProvider &&
                values[2] is ExchangeRateProvider exchangeRateProvider)
            {
                return new GetProfitViewModel(exchangeRateProvider, stockPriceProvider, inventoryItem);
            }

            return null;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
