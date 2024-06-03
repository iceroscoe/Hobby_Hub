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

        public static async Task<City> GetCityByName(string cityName)
        {
            string query = "SELECT cityid, cityname FROM City WHERE cityname = @CityName";
            City city = null;

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();

                using (var interestCmd = new NpgsqlCommand(query, connection))
                {
                    interestCmd.Parameters.AddWithValue("CityName", cityName);

                    using (var reader = await interestCmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            city = new City(
                                reader.GetInt32(0),
                                reader.GetString(1)
                            );
                        }
                    }
                }
            }
            return city;
        }

        public static async Task<City> GetCityById(int cityId)
        {
            string query = "SELECT cityid, cityname FROM City WHERE cityid = @CityId";
            City city = null;

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();

                using (var interestCmd = new NpgsqlCommand(query, connection))
                {
                    interestCmd.Parameters.AddWithValue("CityId", cityId);

                    using (var reader = await interestCmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            city = new City(
                                reader.GetInt32(0),
                                reader.GetString(1)
                            );
                        }
                    }
                }
            }
            return city;
        }
    }
}
