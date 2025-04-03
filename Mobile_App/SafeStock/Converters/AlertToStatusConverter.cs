using System.Globalization;

namespace SafeStock.Converters
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: Converts a boolean alert value to a textual security status

    /// <summary>
    /// Converts a boolean alert value to a textual security status.
    /// </summary>
    public class AlertToStatusConverter : IValueConverter
    {
        /// <summary>
        /// Converts a boolean alert value to a security status string.
        /// </summary>
        /// <param name="value">Boolean indicating alert status.</param>
        /// <param name="targetType">The target binding type.</param>
        /// <param name="parameter">Optional parameter for conversion.</param>
        /// <param name="culture">Culture information.</param>
        /// <returns>"Breach" if alert is true, "Secure" otherwise.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isAlert)
            {
                return isAlert ? "Breach" : "Secure";
            }
            return "Secure";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException(); // One-way binding only
        }
    }
}
