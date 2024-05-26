using Hobby_Hub.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hobby_Hub.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        UserProfile _currentUserProfile;

        public UserProfile CurrentUserProfile
        {
            get => _currentUserProfile;
        }

        public ProfileViewModel()
        {
            InitializeCurrentUser();
        }

        private async void InitializeCurrentUser()
        {
            User currentUser = await CurrentUser.getInstance();
            _currentUserProfile = currentUser.Profile;
        }
    }
}
