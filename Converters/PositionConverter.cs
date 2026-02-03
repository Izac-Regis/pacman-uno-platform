using System;
using System.Globalization;
using System.Windows.Data;

namespace PacMan.Converters
{
    public class PositionConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2 && values[0] is int pos && values[1] is string scaleStr)
            {
                if (int.TryParse(scaleStr, out int scale))
                {
                    return pos * scale;
                }
            }
            return 0;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
