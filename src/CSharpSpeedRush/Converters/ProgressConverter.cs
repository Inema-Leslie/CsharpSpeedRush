using System;
using System.Globalization;
using System.Windows.Data;

namespace CSharpSpeedRush.Converters
{
    /// <summary>
    /// Converts double values for progress display
    /// </summary>
    public class ProgressConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double doubleValue)
            {
                return doubleValue / 100.0; // Convert to 0-1 range for ProgressBar
            }
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}