using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace SafeStock.Converters
{
    public class AlertToStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isAlert)
            {
                return isAlert ? "Breach" : "Secure";
            }
            return "Secure"; // Default value
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException(); // One-way binding only
        }
    }
}
