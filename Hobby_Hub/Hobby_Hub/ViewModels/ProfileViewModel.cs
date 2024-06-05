using Hobby_Hub.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;

namespace Hobby_Hub.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        UserProfile _currentUserProfile;

        private ImageSource _photo;
        public ImageSource Photo
        {
            get => _photo;
            set => SetProperty(ref _photo, value);
        }

        public UserProfile CurrentUserProfile
        {
            get => _currentUserProfile;
            set => SetProperty(ref _currentUserProfile, value);
        }

        public ICommand GoToMatchesCommand { get; }

        public ProfileViewModel()
        {
            GoToMatchesCommand = new Command(GoToMatches);

            InitializeCurrentUser();
        }

        private async void InitializeCurrentUser()
        {

            User currentUser = await CurrentUser.getInstance();
            CurrentUserProfile = currentUser.Profile;
            SetPhotoBytes(CurrentUserProfile.Image);

        }

        private async void GoToMatches()
        {
            await Shell.Current.GoToAsync("SearchPage");
        }
        public void SetPhotoBytes(byte[] imageData)
        {
            if (imageData != null && imageData.Length > 0)
            {
                Photo = ImageSource.FromStream(() => new MemoryStream(imageData));
            }
            else
            {
                Photo = null;
            }
        }
    }
}
