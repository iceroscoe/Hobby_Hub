using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Collections.ObjectModel;
using Hobby_Hub.Models;
using Xamarin.Essentials;
using static Xamarin.Essentials.Permissions;
using System.IO;
using Hobby_Hub.Views;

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

        private ImageSource _currentMatchPhoto;
        public ImageSource CurrentMatchPhoto
        {
            get => _currentMatchPhoto;
            set => SetProperty(ref _currentMatchPhoto, value);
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

        private UserProfile _currentUserProfile;
        public UserProfile CurrentUserProfile
        {
            get => _currentUserProfile;
            set => SetProperty(ref _currentUserProfile, value);
        }

        public ICommand NextMatchCommand { get; }
        public ICommand ApplyMatchCommand { get; }

        public SearchProfilesViewModel()
        {
            NextMatchCommand = new Command(NextMatch);
            ApplyMatchCommand = new Command(ApplyMatch);
            HaveMatches = false;
            InitializeMatches();
        }

        private async void InitializeMatches()
        {
            User currentUser = await CurrentUser.getInstance();
            CurrentUserProfile = currentUser.Profile;

            Matches = await MatchesContext.GetMatchesAsync(CurrentUserProfile.UserProfileId);

            if (Matches.Count != 0 && Matches != null)
            {
                CurrentMatch = Matches[MatchesCounter];
                SetPhotoBytes(CurrentMatch.Image);
                HaveMatches = true;
            }

        }
        private async void ApplyMatch()
        {
            await Chat.CreateChatAsync(CurrentUserProfile.UserProfileId, CurrentMatch.UserProfileId);

            MatchesCounter++;
            if (Matches.Count > MatchesCounter)
            {
                CurrentMatch = Matches[MatchesCounter];
                SetPhotoBytes(CurrentMatch.Image);

            }
            else
            {
                HaveMatches = false;
            }
        }
        private void NextMatch()
        {
            MatchesCounter++;
            if (Matches.Count > MatchesCounter)
            {
                CurrentMatch = Matches[MatchesCounter];
                SetPhotoBytes(CurrentMatch.Image);

            }
            else
            {
                HaveMatches = false;
            }
        }

        public void SetPhotoBytes(byte[] imageData)
        {
            if (imageData != null && imageData.Length > 0)
            {
                // Преобразуем массив байтов в объект ImageSource
                CurrentMatchPhoto = ImageSource.FromStream(() => new MemoryStream(imageData));
            }
            else
            {
                // Если массив байтов пустой или null, устанавливаем Photo в null
                CurrentMatchPhoto = null;
            }
        }
    }
}
