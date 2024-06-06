using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Npgsql;

namespace Hobby_Hub.Models
{
    public static class MessageContext
    {
        private static readonly DBConnector _connector = new DBConnector("Server=93.185.159.1;Port=5432;Database=hobbyhubdb;User Id=postgres;Password=gjRLqyoGsQYr;");

        public static async Task<ChatMessage> CreateMessageAsync(int senderId, string chatText, DateTime time)
        {
            var query = "INSERT INTO message (senderid, chattext, time) VALUES (@SenderId, @ChatText, @Time) RETURNING messageid";
            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@SenderId", senderId),
                new NpgsqlParameter("@ChatText", chatText),
                new NpgsqlParameter("@Time", time)
            };

            var result = await _connector.ExecuteScalarAsync(query, parameters);
            int messageId = Convert.ToInt32(result);

            return new ChatMessage(messageId, senderId, chatText, time);
        }

        public static async Task<ObservableCollection<ChatMessage>> GetMessagesByChatIdAsync(int chatId)
        {
            var query = "SELECT messageid FROM chatmessage WHERE chatid = @ChatId";
            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@ChatId", chatId)
            };

            var result = await _connector.ExecuteReaderAsync(query, parameters);

            var messages = new ObservableCollection<ChatMessage>();

            while (await result.ReadAsync())
            {
                int messageId = result.GetInt32(0);
                var message = await GetMessageByIdAsync(messageId);
                if (message != null)
                {
                    messages.Add(message);
                }
            }

            return messages;
        }

        public static async Task<ChatMessage> GetMessageByIdAsync(int messageId)
        {
            var query = "SELECT * FROM message WHERE messageid = @MessageId";
            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@MessageId", messageId)
            };

            var result = await _connector.ExecuteReaderAsync(query, parameters);

            if (result.HasRows)
            {
                await result.ReadAsync();
                int senderId = result.GetInt32(1);
                string chatText = result.GetString(2);
                DateTime time = result.GetDateTime(3);

                return new ChatMessage(messageId, senderId, chatText, time);
            }
            else
            {
                return null;
            }
        }

        public static async Task<ChatMessage> GetLastMessageAsync(int chatId)
        {
            var query = @"
                SELECT m.messageid
                FROM message AS m
                JOIN chatmessage AS cm ON m.messageid = cm.messageid
                WHERE cm.chatid = @ChatId
                ORDER BY m.time DESC
                LIMIT 1";
            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@ChatId", chatId)
            };

            var result = await _connector.ExecuteScalarAsync(query, parameters);
            if (result != null)
            {
                int messageId = Convert.ToInt32(result);
                return await GetMessageByIdAsync(messageId);
            }
            return null;
        }

        public static async Task<ChatMessage> SendMessageAsync(int chatId, int senderId, string chatText)
        {
            DateTime currentTime = DateTime.UtcNow;

            var message = await CreateMessageAsync(senderId, chatText, currentTime);
            int messageId = message.MessageId;

            var query = "INSERT INTO chatmessage (chatid, messageid) VALUES (@ChatId, @MessageId)";
            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@ChatId", chatId),
                new NpgsqlParameter("@MessageId", messageId)
            };

            await _connector.ExecuteNonQueryAsync(query, parameters);

            return message;
        }
    }
}
