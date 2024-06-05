using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Hobby_Hub.Models;
using Hobby_Hub.Services;
using Npgsql;

namespace Hobby_Hub.Models
{
    public class UserProfile
    {
        private static readonly DBConnector _connector = new DBConnector("Server=93.185.159.1;Port=5432;Database=hobbyhubdb;User Id=postgres;Password=gjRLqyoGsQYr;");

        public int UserProfileId { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public City ProfileCity { get; set; }
        public string Bio { get; set; }
        public byte[] Image { get; set; }
        public ObservableCollection<Interest> Interests { get; set; }

        private UserProfile(int profileId, string name, int age, string gender, byte[] image, ObservableCollection<Interest> interests, string lastName = null, City city = null, string bio = null)
        {
            UserProfileId = profileId;
            Name = name;
            LastName = lastName;
            Age = age;
            Gender = gender;
            ProfileCity = city;
            Bio = bio;
            Image = image;
            Interests = interests;
        }

        public static async Task<UserProfile> CreateUserProfile(int profileId, string name, int age, string gender, City city, byte[] image, ObservableCollection<Interest> interests, string lastName = null, string bio = null)
        {
            var profile_query = "INSERT INTO userprofile (profileId, name, lastName, age, gender, bio, cityid, image) VALUES (@ProfileId, @Name, @LastName, @Age, @Gender, @Bio, @CityId, @Image)";

            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@ProfileId", profileId),
                new NpgsqlParameter("@Name", name),
                new NpgsqlParameter("@LastName", lastName ?? (object)DBNull.Value),
                new NpgsqlParameter("@Age", age),
                new NpgsqlParameter("@Gender", gender),
                new NpgsqlParameter("@Bio", bio ?? (object)DBNull.Value),
                new NpgsqlParameter("@CityId", city.CityId),
                new NpgsqlParameter("@Image", image)
            };

            await _connector.ExecuteNonQueryAsync(profile_query, parameters);

            for (int i = 0; i < interests.Count; i++)
            {
                var profileInterest_query = "INSERT INTO profileinterest (profileid, interestid) VALUES (@ProfileId, @InterestId)";
                var interestParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@ProfileId", profileId),
                    new NpgsqlParameter("@InterestId", interests[i].InterestId)
                };

                await _connector.ExecuteNonQueryAsync(profileInterest_query, interestParams);
            }

            return new UserProfile(profileId, name, age, gender, image, interests, lastName, city, bio);
        }

        public static async Task<UserProfile> GetProfileById(int profileId)
        {
            var query = $"SELECT * FROM userprofile WHERE profileid = '{profileId}'";
            var result = await _connector.ExecuteReaderAsync(query);

            if (result.HasRows)
            {
                await result.ReadAsync();
                string name = result.GetString(1);
                string lastName = result.GetString(2);
                int age = result.GetInt32(3);
                string gender = result.GetString(4);
                int cityid = result.GetInt32(6);
                string bio = result.GetString(5);
                byte[] image = (byte[])result["image"];
                ObservableCollection<Interest> interests = await InterestContext.GetProfileInterestsAsync(profileId);
                City city = await CityContext.GetCityById(cityid);

                return new UserProfile(profileId, name, age, gender, image, interests, lastName, city, bio);
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> SaveUserProfile()
        {
            var query = $"UPDATE user_profiles SET name = '{Name}', lastName = '{LastName}', age = '{Age}', gender = '{Gender}', bio = '{Bio}', cityid = '{ProfileCity.CityId}', 'image = '{Image}' WHERE name = '{Name}' AND lastName = '{LastName}'";
            int rowsAffected = await _connector.ExecuteNonQueryAsync(query);
            return rowsAffected > 0;
        }
    }
}
