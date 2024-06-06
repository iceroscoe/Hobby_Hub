using Hobby_Hub.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Hobby_Hub.ViewModels
{
    public class ChatViewModel : BaseViewModel
    {
        private ObservableCollection<Chat> _chats;
        public ObservableCollection<Chat> Chats
        {
            get => _chats;
            set => SetProperty(ref _chats, value);
        }

        private bool _isChatListEmpty;
        public bool IsChatListEmpty
        {
            get => _isChatListEmpty;
            set => SetProperty(ref _isChatListEmpty, value);
        }

        public ChatViewModel()
        {
            InitializeChats();
        }

        private async void InitializeChats()
        {
            User currentUser = await CurrentUser.getInstance();
            UserProfile currentUserProfile = currentUser.Profile;

            Chats = await Chat.GetChatsByProfileIdAsync(currentUserProfile.UserProfileId);
            IsChatListEmpty = Chats.Count == 0;
        }
    }

}
