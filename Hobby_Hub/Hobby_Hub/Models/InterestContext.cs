using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Npgsql;

namespace Hobby_Hub.Models
{
    public static class InterestContext
    {
        private static readonly string connectionString = "Server=93.185.159.1;Port=5432;Database=hobbyhubdb;User Id=postgres;Password=gjRLqyoGsQYr;";

        public static async Task<ObservableCollection<Interest>> GetInterestsByProfileAsync(int profileId)
        {
            var interests = new ObservableCollection<Interest>();

            string interestQuery = @"
                SELECT i.interestid, i.interestname
                FROM ProfileInterest pi
                INNER JOIN Interests i ON pi.interestid = i.interestid
                WHERE pi.profileid = @ProfileId";

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();

                using (var interestCmd = new NpgsqlCommand(interestQuery, connection))
                {
                    interestCmd.Parameters.AddWithValue("@ProfileId", profileId);

                    using (var reader = await interestCmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            interests.Add(new Interest(
                                reader.GetInt32(0),
                                reader.GetString(1)
                            ));
                        }
                    }
                }
            }

            return interests;
        }

        public static async Task<Interest> GetInterestByName(string interestName)
        {
            string query = "SELECT interestid, interestname FROM Interests WHERE interestname = @InterestName";
            Interest interest = null;

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();

                using (var interestCmd = new NpgsqlCommand(query, connection))
                {
                    interestCmd.Parameters.AddWithValue("InterestName", interestName);

                    using (var reader = await interestCmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            interest = new Interest(
                                reader.GetInt32(0),
                                reader.GetString(1)
                            );
                        }
                    }
                }
            }

            return interest;
        }

        public static async Task<ObservableCollection<Interest>> GetInterestsByNames(List<string> interestNames)
        {
            var interests = new ObservableCollection<Interest>();

            if (interestNames == null || interestNames.Count == 0)
            {
                return interests;
            }

            var parameterNames = new List<string>();
            for (int i = 0; i < interestNames.Count; i++)
            {
                parameterNames.Add($"@InterestName{i}");
            }

            string query = $"SELECT interestid, interestname FROM Interests WHERE interestname IN ({string.Join(", ", parameterNames)})";

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (var cmd = new NpgsqlCommand(query, connection))
                {
                    for (int i = 0; i < interestNames.Count; i++)
                    {
                        cmd.Parameters.AddWithValue($"InterestName{i}", interestNames[i]);
                    }

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            interests.Add(new Interest(
                                reader.GetInt32(0),
                                reader.GetString(1)
                            ));
                        }
                    }
                }
            }

            return interests;
        }

        public static async Task<ObservableCollection<Interest>> GetProfileInterestsAsync(int profileId)
        {
            var interests = new ObservableCollection<Interest>();

            string query = @"
                SELECT i.interestid, i.interestname 
                FROM profileinterest pi
                INNER JOIN interests i ON pi.interestid = i.interestid
                WHERE pi.profileid = @ProfileId";

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (var cmd = new NpgsqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("ProfileId", profileId);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            interests.Add(new Interest(
                                reader.GetInt32(0),
                                reader.GetString(1)
                            ));
                        }
                    }
                }
            }
            return interests;
        }
    }
}
