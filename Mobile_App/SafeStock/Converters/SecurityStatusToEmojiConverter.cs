using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace SafeStock.Converters
{
    public class SecurityStatusToEmojiConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status.Equals("Breach", StringComparison.OrdinalIgnoreCase) ? "🔴" : "🟢";
            }
            return "❓";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
