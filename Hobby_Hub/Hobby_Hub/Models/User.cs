using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Hobby_Hub.Models;
using Hobby_Hub.Services;
using Hobby_Hub.ViewModels;

namespace Hobby_Hub.Models
{
    public class User
    {
        private static readonly DBConnector _connector = new DBConnector("Server=93.185.159.1;Port=5432;Database=hobbyhubdb;User Id=postgres;Password=gjRLqyoGsQYr;");

        public int UserId { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string Email { get; set; }

        public UserProfile Profile;

        private User(int id, string login, string password, string email)
        {
            UserId = id;
            Login = login;
            Password = password;
            Email = email;
        }

        private User(int id, string login, string password, string email, UserProfile profile)
        {
            UserId = id;
            Login = login;
            Password = password;
            Email = email;
            Profile = profile;
        }

        public static async Task<User> CreateUser(string email, string login, string password, string confirmPassword)
        {
            
                // Валидация email перед созданием пользователя
                if (!DataValidationService.ValidateEmail(email))
                {
                    throw DataValidationException.InvalidEmail();
                }

                // Валидация логина перед созданием пользователя
                if (!await DataValidationService.ValidateLogin(login))
                {
                    throw DataValidationException.InvalidLogin();
                }

                // Валидация пароля перед созданием пользователя
                if (!(DataValidationService.ValidatePassword(password)))
                {
                    throw DataValidationException.InvalidPassword();
                }

                // Подтверждение пароля
                if (!DataValidationService.ConfirmPassword(password, confirmPassword))
                {
                    throw DataValidationException.PasswordsDoNotMatch();
                }

                string hashedPassword = PasswordHashing.HashPassword(password);

                var query = $"INSERT INTO users (login, password, email) VALUES ('{login}', '{hashedPassword}', '{email}') RETURNING userid";
                var result = await _connector.ExecuteScalarAsync(query);

                int id = Convert.ToInt32(result);

                return new User(id, login, hashedPassword, email);
        }

        public async Task<bool> SaveUser()
        {
            string hashedPassword = PasswordHashing.HashPassword(Password);

            var query = $"UPDATE users SET password = '{hashedPassword}', email = '{Email}' WHERE login = '{Login}'";
            int rowsAffected = await _connector.ExecuteNonQueryAsync(query);
            return rowsAffected > 0;
        }

        public static async Task<User> getUserByLogin(string login)
        {
            var query = $"SELECT * FROM users WHERE login = '{login}'";
            var result = await _connector.ExecuteReaderAsync(query);

            if (result.HasRows)
            {
                await result.ReadAsync();
                int id = result.GetInt32(0);
                string password = result.GetString(2);
                string email = result.GetString(3);
                int profileId = 0;
                if (result.GetString(1) != null) 
                {
                     profileId = result.GetInt32(1);
                }

                return new User(id, login, password, email, await UserProfile.GetProfileById(profileId));
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> LoginExists(string login)
        {

            var query = $"SELECT COUNT(*) FROM users WHERE login = '{login}'";
            var result = await _connector.ExecuteScalarAsync(query);
            return Convert.ToInt32(result) > 0;
        }

        public async Task<bool> EmailExists(string email)
        {
            var query = $"SELECT COUNT(*) FROM users WHERE email = '{email}'";
            var result = await _connector.ExecuteScalarAsync(query);
            return Convert.ToInt32(result) > 0;
        }
        
        public async Task<string> GetPasswordByLogin(string login)
        {
            var query = $"SELECT password FROM users WHERE login = '{login}'";
            var result = await _connector.ExecuteScalarAsync(query);
            return Convert.ToString(result);
        }

        public async Task<bool> BindProfileToUser(UserProfile profile)
        {
            Profile = profile;

            var query = "$UPDATE users SET profileid = '{profile.UserProfileId}' WHERE userid = '{UserId}'";
            int rowsAffected = await _connector.ExecuteNonQueryAsync(query);
            return rowsAffected > 0;
        }
    }
}