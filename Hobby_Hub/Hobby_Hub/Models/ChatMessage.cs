using Hobby_Hub.ViewModels;
using System;
using System.Drawing;

namespace Hobby_Hub.Models
{
    public class ChatMessage : BaseViewModel
    {
        public int MessageId { get; set; }
        public int SenderId { get; set; }
        public string ChatText { get; set; }
        public DateTime Time { get; set; }

        public ChatMessage(int messageId, int senderId, string chatText, DateTime time)
        {
            MessageId = messageId;
            SenderId = senderId;
            ChatText = chatText;
            Time = time;
        }

        public ChatMessage(int senderId, string chatText, DateTime time)
        {
            SenderId = senderId;
            ChatText = chatText;
            Time = time;
        }

        private Color _messageColor;
        public Color MessageColor
        {
            get => _messageColor;
            set => SetProperty(ref _messageColor, value);
        }
    }
}
