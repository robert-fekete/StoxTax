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
                var currency = (string)values[1];
                if (values[0] is decimal decimalValue)
                {
                    return $"{decimalValue:#,0.##} {currency}";
                }
                else if (values[0] is int integerValue)
                {
                    return $"{integerValue:#,##0} {currency}";
                }
                else if (values[0] is string stringValue)
                {
                    return $"{stringValue} {currency}";
                }

                return null;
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
