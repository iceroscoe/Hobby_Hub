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
        private ObservableCollection<UserProfile> _userProfiles;
        public ObservableCollection<UserProfile> UserProfiles
        {
            get => _userProfiles;
            set => SetProperty(ref _userProfiles, value);
        }

        public SearchProfilesViewModel()
        {
             
        }
    }
}
