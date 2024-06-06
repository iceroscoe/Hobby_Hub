using Hobby_Hub.Models;
using Hobby_Hub.Services;
using Hobby_Hub.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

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

        public ICommand GoToChatCommand { get; }
        public ChatViewModel()
        {
            GoToChatCommand = new Command<int>(async (chatId) => await GoToChat(chatId));

            InitializeChats();
        }

        private async void InitializeChats()
        {
            User currentUser = await CurrentUser.getInstance();
            UserProfile currentUserProfile = currentUser.Profile;

            Chats = await Chat.GetChatsByProfileIdAsync(currentUserProfile.UserProfileId);
            IsChatListEmpty = Chats.Count == 0;
        }

        public async Task GoToChat(int chatId)
        {
            ChatIdHolder.CurrentChatId = chatId;
            await Shell.Current.GoToAsync("MessagesPage");
        }


    }

}
