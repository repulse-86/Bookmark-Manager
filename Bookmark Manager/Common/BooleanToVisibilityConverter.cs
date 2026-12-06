using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Data;

namespace Bookmark_Manager.Common
{
    /// <summary>
    /// Converts a bool to a Visibility value. Pass "invert" as the converter
    /// parameter to hide when the value is true.
    /// </summary>
    public sealed class BooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            bool flag = value is bool && (bool)value;
            bool invert = string.Equals(parameter as string, "invert", StringComparison.OrdinalIgnoreCase);
            if (invert)
            {
                flag = !flag;
            }

            return flag ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            return value is Visibility && (Visibility)value == Visibility.Visible;
        }
    }
}
