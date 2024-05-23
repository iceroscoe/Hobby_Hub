using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Xamarin.Forms;

namespace Hobby_Hub.Services
{
    internal class PasswordVisibilityImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isVisible = (bool)value;
            return isVisible ? "https://cdn-icons-png.flaticon.com/128/158/158746.png" : "https://cdn-icons-png.flaticon.com/128/2767/2767146.png";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
