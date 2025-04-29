using System.Globalization;

namespace SafeStock.Converters
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: Converts a security status string into a corresponding emoji

    /// <summary>
    /// Converts a security status string into a corresponding emoji.
    /// </summary>
    public class SecurityStatusToEmojiConverter : IValueConverter
    {
        /// <summary>
        /// Converts a security status string into an emoji representation.
        /// </summary>
        /// <param name="value">Security status string.</param>
        /// <param name="targetType">The target binding type.</param>
        /// <param name="parameter">Optional parameter for conversion.</param>
        /// <param name="culture">Culture information.</param>
        /// <returns>🔴 for "Breach", 🟢 for "Secure", ❓ otherwise.</returns>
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
