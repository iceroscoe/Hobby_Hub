using Hobby_Hub.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Hobby_Hub.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ChatPage : ContentPage
    {
        public ChatPage()
        {
            InitializeComponent();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (ButtonState.IsSearchButtonSelected)
            {
                BottomNavigation.searchButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.search_icon_black.png");
            }
            if (ButtonState.IsChatButtonSelected)
            {
                BottomNavigation.chatButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.chat_icon_black.png");
            }
            if (ButtonState.IsEventsButtonSelected)
            {
                BottomNavigation.eventsButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.events_icon_black.png");
            }
            if (ButtonState.IsProfileButtonSelected)
            {
                BottomNavigation.profileButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.profile_icon_black.png");
            }
        }
 

    }
}