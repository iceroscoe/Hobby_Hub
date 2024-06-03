using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Hobby_Hub.Models;
using Hobby_Hub.Services;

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
        public string Image { get; set; }
        public ObservableCollection<Interest> Interests { get; set; }

        private UserProfile(int profileId, string name, int age, string gender, ObservableCollection<Interest> interests, string lastName = null, City city = null, string bio = null, string image = null)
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

        public static async Task<UserProfile> CreateUserProfile(int profileId, string name, int age, string gender, ObservableCollection<Interest> interests, string lastName = null, City city = null, string bio = null, string image = null)
        {
            var profile_query = $"INSERT INTO userprofile (profileId, name, lastName, age, gender, bio, cityid, image) VALUES ('{profileId}', '{name}', '{lastName}', '{age}', '{gender}', '{bio}', '{city.CityId}', '{image}')";
            await _connector.ExecuteNonQueryAsync(profile_query);

            for (int i = 0; i < interests.Count; i++)
            {
                var profileInterest_query = $"INSERT INTO profileinterest (profileid, interestid) VALUES ('{profileId}', '{interests[i].InterestId}')";
                await _connector.ExecuteNonQueryAsync(profileInterest_query);
            }

            return new UserProfile(profileId, name, age, gender, interests, lastName, city, bio, image);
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
                int cityid = result.GetInt32(7);
                string bio = result.GetString(5);
                string image = result.GetString(6);
                ObservableCollection<Interest> interests = await InterestContext.GetProfileInterestsAsync(profileId);
                City city = await CityContext.GetCityById(cityid);

                return new UserProfile(profileId, name, age, gender, interests, lastName, city, bio, image);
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
