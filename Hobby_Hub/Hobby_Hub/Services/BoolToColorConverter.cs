using Syncfusion.XForms.Themes;
using System;
using System.Globalization;
using Xamarin.Forms;

namespace Hobby_Hub.Services
{
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isSelected && targetType == typeof(Color))
            {
                string[] colors = parameter?.ToString()?.Split('|');
                if (colors != null && colors.Length == 2)
                {
                    Color trueColor = Color.FromHex(colors[0]);
                    Color falseColor = Color.FromHex(colors[1]);
                    return isSelected ? trueColor : falseColor;
                }
            }

            // Возвращаем белый цвет по умолчанию
            return Color.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
