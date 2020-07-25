using System;
using System.Globalization;
using System.Windows.Data;

namespace StoxTax.View
{
    class CurrencyConverter : IMultiValueConverter
    {
        public object? Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var value = (decimal)values[0];
                var currency = (string)values[1];

                return $"{value:#,0.##} {currency}";
            }
            catch (InvalidCastException)
            {
                return null;
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
