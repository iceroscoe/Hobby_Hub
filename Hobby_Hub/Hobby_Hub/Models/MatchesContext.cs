using Npgsql;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;

namespace Hobby_Hub.Models
{
    public static class MatchesContext
    {
        private static readonly string connectionString = "Server=93.185.159.1;Port=5432;Database=hobbyhubdb;User Id=postgres;Password=gjRLqyoGsQYr;";

        public static async Task<ObservableCollection<UserProfile>> GetMatchesAsync(int profileId)
        {
            var matches = new ObservableCollection<UserProfile>();

            string query = @"
        WITH CurrentUserProfile AS (
            SELECT pi.InterestId, ic.CategoryId
            FROM UserProfile AS up
            JOIN ProfileInterest AS pi ON up.ProfileId = pi.ProfileId
            JOIN InterestCategory AS ic ON pi.InterestId = ic.InterestId
            WHERE up.ProfileId = @ProfileId
        ),
        Matches AS (
            SELECT p.ProfileId, 
                COUNT(CASE WHEN pi.InterestId = cpi.InterestId THEN 1 END) AS DirectMatches,
                COUNT(CASE WHEN ic.CategoryId = cic.CategoryId THEN 1 END) AS CategoryMatches,
                COUNT(pi.InterestId) AS TotalMatches
            FROM UserProfile AS p
            LEFT JOIN ProfileInterest AS pi ON p.ProfileId = pi.ProfileId
            LEFT JOIN InterestCategory AS ic ON pi.InterestId = ic.InterestId
            LEFT JOIN CurrentUserProfile AS cpi ON pi.InterestId = cpi.InterestId
            LEFT JOIN CurrentUserProfile AS cic ON ic.CategoryId = cic.CategoryId
            WHERE p.ProfileId != @ProfileId  -- Исключить текущий профиль из сравнения
            AND NOT EXISTS (
                SELECT 1 FROM chat_participant cp1
                JOIN chat_participant cp2 ON cp1.chatid = cp2.chatid
                WHERE cp1.profileid = @ProfileId AND cp2.profileid = p.ProfileId
            )
            GROUP BY p.ProfileId
        )
        SELECT m.ProfileId
        FROM Matches AS m
        ORDER BY m.DirectMatches DESC, m.CategoryMatches DESC, m.TotalMatches DESC;";

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();

                using (var cmd = new NpgsqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("ProfileId", profileId);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (!reader.HasRows)
                        {
                            return null;
                        }
                        else
                        {
                            while (await reader.ReadAsync())
                            {
                                matches.Add(await UserProfile.GetProfileById(reader.GetInt32(0)));
                            }
                        }
                    }
                }
            }
            return matches;
        }

    }
}
