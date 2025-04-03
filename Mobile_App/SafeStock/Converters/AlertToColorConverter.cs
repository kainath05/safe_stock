namespace SafeStock.Converters
{

    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: Converts a boolean alert value to a corresponding color

    /// <summary>
    /// Converts a boolean alert value to a corresponding color.
    /// </summary>
    public class AlertToColorConverter : IValueConverter
    {
        /// <summary>
        /// Converts a boolean alert value to a color.
        /// </summary>
        /// <param name="value">Boolean indicating alert status.</param>
        /// <param name="targetType">The target binding type.</param>
        /// <param name="parameter">Optional parameter for conversion.</param>
        /// <param name="culture">Culture information.</param>
        /// <returns>Red color if alert is true, green otherwise.</returns>
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is bool isAlert && isAlert)
                return Color.FromArgb("#D9534F");
            return Color.FromArgb("#4CAF50");
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
