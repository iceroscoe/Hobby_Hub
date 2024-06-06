using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Hobby_Hub.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class BottomNavigation : ContentView
	{
        public static Image searchButtonImage;
        public static Image chatButtonImage;
        public static Image eventsButtonImage;
        public static Image profileButtonImage;


        public BottomNavigation ()
		{
            InitializeComponent();

            var searchButtonImage = this.FindByName<Image>("searchButtonImage");
            var chatButtonImage = this.FindByName<Image>("chatButtonImage");
            var eventsButtonImage = this.FindByName<Image>("eventsButtonImage");
            var profileButtonImage = this.FindByName<Image>("profileButtonImage");


            searchButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.search_icon_white.png");
            chatButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.chat_icon_white.png");
            eventsButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.events_icon_white.png");
            profileButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.profile_icon_white.png");

        }
        private void SetDefaultImages()
        {
            searchButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.search_icon_white.png");
            chatButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.chat_icon_white.png");
            eventsButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.events_icon_white.png");
            profileButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.profile_icon_white.png");
        }
        private void SearchButtonTap(object sender, EventArgs e)
        {
            SetDefaultImages();
            searchButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.search_icon_black.png");
            ButtonState.IsSearchButtonSelected = true;
            ButtonState.IsChatButtonSelected = false;
            ButtonState.IsEventsButtonSelected = false;
            ButtonState.IsProfileButtonSelected = false;
        }
        private void ChatButtonTap(object sender, EventArgs e)
        {
            SetDefaultImages(); 
            chatButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.chat_icon_black.png");
            ButtonState.IsSearchButtonSelected = false;
            ButtonState.IsChatButtonSelected = true;
            ButtonState.IsEventsButtonSelected = false;
            ButtonState.IsProfileButtonSelected = false;
        }
        private void EventsButtonTap(object sender, EventArgs e)
        {
            SetDefaultImages(); 
            eventsButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.events_icon_black.png");
            ButtonState.IsSearchButtonSelected = false;
            ButtonState.IsChatButtonSelected = false;
            ButtonState.IsEventsButtonSelected = true;
            ButtonState.IsProfileButtonSelected = false;
        }
        private void ProfileButtonTap(object sender, EventArgs e)
        {
            SetDefaultImages();
            profileButtonImage.Source = ImageSource.FromResource("Hobby_Hub.img.profile_icon_black.png");
            ButtonState.IsSearchButtonSelected = false;
            ButtonState.IsChatButtonSelected = false;
            ButtonState.IsEventsButtonSelected = false;
            ButtonState.IsProfileButtonSelected = true;
        }

    }
}