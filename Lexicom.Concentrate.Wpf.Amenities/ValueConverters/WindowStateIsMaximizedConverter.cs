using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Lexicom.Concentrate.Wpf.Amenities.ValueConverters;

public class WindowStateIsMaximizedConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is true ? WindowState.Maximized : WindowState.Normal;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is WindowState.Maximized;
    }
}
