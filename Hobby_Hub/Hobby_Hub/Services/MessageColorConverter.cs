using Hobby_Hub.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Xamarin.Forms;

namespace Hobby_Hub.Services
{
    public class MessageColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (!(value is ChatMessage chatMessage))
                return Color.Black; // Default color

            // Check if the message sender is the current user profile
            bool isCurrentUser = chatMessage.SenderId == CurrentUser.getInstance().Result.Profile.UserProfileId;

            // Set color based on the sender
            return isCurrentUser ? Color.Blue : Color.Red;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
