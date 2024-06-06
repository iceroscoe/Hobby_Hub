using Hobby_Hub.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;

namespace Hobby_Hub.ViewModels
{
    public class MessagesViewModel : BaseViewModel
    {
        private UserProfile _currentUserProfile;
        public UserProfile CurrentUserProfile
        {
            get => _currentUserProfile;
            set => SetProperty(ref _currentUserProfile, value);
        }

        private Chat _currentChat;
        public Chat CurrentChat
        {
            get => _currentChat;
            set => SetProperty(ref _currentChat, value);
        }
        
        private ObservableCollection<ChatMessage> _messages;
        public ObservableCollection<ChatMessage> Messages
        {
            get => _messages;
            set => SetProperty(ref _messages, value);
        }
        public int IdChat { get; set; }

        private string _messageText;
        public string MessageText
        {
            get => _messageText;
            set => SetProperty(ref _messageText, value);
        }

        public ICommand SendMessageCommand { get; }
        public MessagesViewModel(int chatId) 
        {
            SendMessageCommand = new Command(SendMessage);
            IdChat = chatId;
            InitializeCurrentChat();
            Messages = new ObservableCollection<ChatMessage>();
            Messages = CurrentChat.Messages;
        }
            
        private async void InitializeCurrentChat()
        {
            CurrentChat = await Chat.GetChatByIdAsync(IdChat);
        }

        private async void SendMessage()
        {
            User currentUser = await CurrentUser.getInstance();
            CurrentUserProfile = currentUser.Profile;

            ChatMessage newMessage = await MessageContext.SendMessageAsync(CurrentChat.ChatId, CurrentUserProfile.UserProfileId, MessageText);
            Messages.Add(newMessage);
        }
    }


}
