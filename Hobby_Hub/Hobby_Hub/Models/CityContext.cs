using Npgsql;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;

namespace Hobby_Hub.Models
{
    public static class CityContext
    {
        private static readonly string connectionString = "Server=93.185.159.1;Port=5432;Database=hobbyhubdb;User Id=postgres;Password=gjRLqyoGsQYr;";

        public static async Task<ObservableCollection<City>> GetCitiesAsync()
        {
            var cities = new ObservableCollection<City>();

            string query = "SELECT * FROM City ORDER BY cityname ASC";

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();

                using (var categoryCmd = new NpgsqlCommand(query, connection))
                {
                    using (var reader = await categoryCmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            cities.Add(new City(
                                reader.GetInt32(0),
                                reader.GetString(1)
                            ));
                        }
                    }
                }
            }
            return cities;
        }
    }
}
