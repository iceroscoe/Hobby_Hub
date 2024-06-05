using System;

namespace Hobby_Hub.Models
{
    public class ChatMessage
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
    }
}
