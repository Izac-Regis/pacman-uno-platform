using System;
using System.Globalization;
using System.Windows.Data;

namespace PacMan.Converters
{
    public class PositionConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2 && values[0] is int pos)
            {
                int scale = 0;
                if (values[1] is int s) scale = s;
                else if (values[1] is string str && int.TryParse(str, out int parsed)) scale = parsed;

                if (scale > 0) return pos * scale;
            }
            return 0;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
