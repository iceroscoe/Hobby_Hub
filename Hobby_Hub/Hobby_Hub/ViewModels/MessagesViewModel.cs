using Hobby_Hub.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Hobby_Hub.ViewModels
{
    public class MessagesViewModel : BaseViewModel
    {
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
        public MessagesViewModel(int chatId) 
        {
            IdChat = chatId;
            InitializeCurrentChat();
            //Messages = CurrentChat.Messages;
        }
            
        private async void InitializeCurrentChat()
        {
            CurrentChat = await Chat.GetChatByIdAsync(IdChat);
        }
    }


}
