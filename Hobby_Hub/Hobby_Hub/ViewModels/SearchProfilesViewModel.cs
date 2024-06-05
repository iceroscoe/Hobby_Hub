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
        private ObservableCollection<UserProfile> _matches = new ObservableCollection<UserProfile>(); 
        public ObservableCollection<UserProfile> Matches
        {
            get => _matches;
            set => SetProperty(ref _matches, value);
        }

        private UserProfile _currentMatch;
        public UserProfile CurrentMatch
        {
            get => _currentMatch;
            set => SetProperty(ref _currentMatch, value);
        }

        private int _matchesCounter = 0;
        public int MatchesCounter
        {
            get => _matchesCounter;
            set => SetProperty(ref _matchesCounter, value);
        }

        private bool _haveMatches;
        public bool HaveMatches
        {
            get => _haveMatches;
            set => SetProperty(ref _haveMatches, value);
        }

        public SearchProfilesViewModel()
        {
            HaveMatches = false;
            InitializeMatches();
            if (Matches.Count != 0 && Matches != null)
            {
                CurrentMatch = Matches[MatchesCounter];
                HaveMatches = true;
            }
        }

        private async void InitializeMatches()
        {
            User currentUser = await CurrentUser.getInstance();
            UserProfile currentUserProfile = currentUser.Profile;

            Matches = await MatchesContext.GetMatchesAsync(currentUserProfile.UserProfileId);

        }
    }
}
