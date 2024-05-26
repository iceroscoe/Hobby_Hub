using System;
using System.Collections.Generic;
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
        public string City { get; set; }
        public string Bio { get; set; }
        public byte[] Image { get; set; }

        private UserProfile(int profileId, string name, int age, string gender, string lastName = null, string city = null, string bio = null, byte[] image = null)
        {
            UserProfileId = profileId;
            Name = name;
            LastName = lastName;
            Age = age;
            Gender = gender;
            City = city;
            Bio = bio;
            Image = image;
        }

        public static async Task<UserProfile> CreateUserProfile(int profileId, string name, int age, string gender, string lastName = null, string city = null, string bio = null, byte[] image = null)
        {
            var query = $"INSERT INTO userprofile (profileId, name, lastName, age, gender, bio, city, image) VALUES ('{profileId}', '{name}', '{lastName}', '{age}', '{gender}', '{bio}', '{city}', '{image}')";
            await _connector.ExecuteNonQueryAsync(query);

            return new UserProfile(profileId, name, age, gender, lastName, city, bio, image);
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
                string city = result.GetString(5);
                string bio = result.GetString(6);
                byte[] image = result.GetFieldValue<byte[]>(7);

                return new UserProfile(profileId, name, age, gender, lastName, city, bio, image);
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> SaveUserProfile()
        {
            var query = $"UPDATE user_profiles SET name = '{Name}', lastName = '{LastName}', age = '{Age}', gender = '{Gender}', bio = '{Bio}', city = '{City}', 'image = '{Image}' WHERE name = '{Name}' AND lastName = '{LastName}'";
            int rowsAffected = await _connector.ExecuteNonQueryAsync(query);
            return rowsAffected > 0;
        }
    }
}
