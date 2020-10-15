using StoxTax.Core.Accounting;
using System;
using System.Globalization;
using System.Windows.Data;

namespace StoxTax.View.Alarms.AddAlarm
{
    class InventoryItemToAlarmConverter : IValueConverter
    {
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is InventoryItem inventoryItem)
            {
                return new AddAlarmViewModel(inventoryItem);
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
