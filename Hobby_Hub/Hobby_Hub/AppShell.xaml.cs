using Hobby_Hub.ViewModels;
using Hobby_Hub.Views;
using System;
using System.Collections.Generic;
using Xamarin.Forms;

namespace Hobby_Hub
{
    public partial class AppShell : Xamarin.Forms.Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));

            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));

            Routing.RegisterRoute(nameof(ForgotPasswordPage), typeof(ForgotPasswordPage));

            Routing.RegisterRoute(nameof(SetGenderPage), typeof(SetGenderPage));

            Routing.RegisterRoute(nameof(SetInterestsPage), typeof(SetInterestsPage));

            Routing.RegisterRoute(nameof(SetNamePage), typeof(SetNamePage));

            Routing.RegisterRoute(nameof(SetAgePage), typeof(SetAgePage));

            Routing.RegisterRoute(nameof(SetBioPage), typeof(SetBioPage));

            Routing.RegisterRoute(nameof(SetPhotoPage), typeof(SetPhotoPage));

            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));

            Routing.RegisterRoute(nameof(SearchPage), typeof(SearchPage));

            Routing.RegisterRoute(nameof(ChatPage), typeof(ChatPage));

            Routing.RegisterRoute(nameof(EventsPage), typeof(EventsPage));

            Routing.RegisterRoute(nameof(SetCityPage), typeof(SetCityPage));

            Routing.RegisterRoute(nameof(PreviewPage), typeof(PreviewPage));

            Routing.RegisterRoute(nameof(MessagesPage), typeof(MessagesPage));

            Routing.RegisterRoute(nameof(ChatPage), typeof(ChatPage));


            Routing.RegisterRoute(nameof(ProfileEditPage), typeof(ProfileEditPage));

        }

        private async void OnMenuItemClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}