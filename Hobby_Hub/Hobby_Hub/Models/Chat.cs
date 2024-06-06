using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Npgsql;

namespace Hobby_Hub.Models
{
    public class Chat
    {
        private static readonly DBConnector _connector = new DBConnector("Server=93.185.159.1;Port=5432;Database=hobbyhubdb;User Id=postgres;Password=gjRLqyoGsQYr;");

        public int ChatId { get; set; }
        public ObservableCollection<int> Participants { get; set; }
        public ObservableCollection<ChatMessage> Messages { get; set; }

        public DateTime LastMessageTime;
        private Chat(int chatId, ObservableCollection<int> participants)
        {
            ChatId = chatId;
            Participants = participants;
            Messages = new ObservableCollection<ChatMessage>();
        }

        public static async Task<Chat> CreateChatAsync(int profileId1, int profileId2)
        {
            var query = "INSERT INTO chat DEFAULT VALUES RETURNING chatid";
            var chatId = Convert.ToInt32(await _connector.ExecuteScalarAsync(query));

            var participantQuery = "INSERT INTO chat_participant (chatid, profileid) VALUES (@ChatId, @ProfileId)";
            var parameters1 = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@ChatId", chatId),
                new NpgsqlParameter("@ProfileId", profileId1)
            };
            var parameters2 = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@ChatId", chatId),
                new NpgsqlParameter("@ProfileId", profileId2)
            };
            await _connector.ExecuteNonQueryAsync(participantQuery, parameters1);
            await _connector.ExecuteNonQueryAsync(participantQuery, parameters2);

            var participants = new ObservableCollection<int> { profileId1, profileId2 };
            return new Chat(chatId, participants);
        }

        public static async Task<Chat> GetChatByIdAsync(int chatId)
        {
            var query = "SELECT profileid FROM chat_participant WHERE chatid = @ChatId";
            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@ChatId", chatId)
            };

            var result = await _connector.ExecuteReaderAsync(query, parameters);

            var participants = new ObservableCollection<int>();
            while (await result.ReadAsync())
            {
                participants.Add(result.GetInt32(0));
            }

            if (participants.Count == 0)
            {
                return null;
            }

            var chat = new Chat(chatId, participants);
            chat.Messages = await MessageContext.GetMessagesByChatIdAsync(chatId);

            return chat;
        }

        public static async Task<ObservableCollection<Chat>> GetChatsByProfileIdAsync(int profileId)
        {
            var query = "SELECT chatid FROM chat_participant WHERE profileid = @ProfileId";
            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@ProfileId", profileId)
            };

            var result = await _connector.ExecuteReaderAsync(query, parameters);

            var chats = new ObservableCollection<Chat>();

            while (await result.ReadAsync())
            {
                int chatId = result.GetInt32(0);
                var chat = await GetChatByIdAsync(chatId);
                if (chat != null)
                {
                    chats.Add(chat);
                }
            }

            return chats;
        }

        public static async Task<Chat> GetLastChatAsync(int profileId)
        {
            var query = @"
                SELECT c.chatid
                FROM chat AS c
                JOIN chat_participant AS cp ON c.chatid = cp.chatid
                WHERE cp.profileid = @ProfileId
                ORDER BY c.chatid DESC
                LIMIT 1";
            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@ProfileId", profileId)
            };

            var result = await _connector.ExecuteScalarAsync(query, parameters);
            if (result != null)
            {
                int chatId = Convert.ToInt32(result);
                return await GetChatByIdAsync(chatId);
            }
            return null;
        }
    }
}
