using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Collections.ObjectModel;
using Hobby_Hub.Models;
using Xamarin.Essentials;

namespace Hobby_Hub.ViewModels
{
    internal class SearchProfilesViewModel : BaseViewModel
    {
        private ObservableCollection<UserProfile> _profiles;
        public ObservableCollection<UserProfile> Profiles
        {
            get => _profiles;
            set => SetProperty(ref _profiles, value);
        }

        private UserProfile _currentProfile;
        public UserProfile CurrentProfile
        {
            get => _currentProfile;
            set => SetProperty(ref _currentProfile, value);
        }

        public SearchProfilesViewModel()
        {
             
        }
    }
}
