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
                INNER JOIN Interest i ON pi.interestid = i.interestid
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
    }
}
