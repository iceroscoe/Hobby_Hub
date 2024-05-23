using Hobby_Hub.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Hobby_Hub.Services
{
    public class DataValidationService
    {
        private static readonly DBConnector _connector = new DBConnector("Server=93.185.159.1;Port=5432;Database=hobbyhubdb;User Id=postgres;Password=gjRLqyoGsQYr;");

        public static bool ValidateEmail(string email)
        {
            // Регулярное выражение для проверки адреса электронной почты
            string emailPattern = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";

            // Проверка соответствия адреса электронной почты регулярному выражению
            return Regex.IsMatch(email, emailPattern);
        }

        public static async Task<bool> ValidateLogin(string login)
        {
            var pattern = @"^[a-zA-Z0-9_-]{3,20}$";
            if (!Regex.IsMatch(login, pattern))
                return false;

            // Проверка наличия логина в базе данных
            var query = $"SELECT COUNT(*) FROM users WHERE login = '{login}'";
            var count = Convert.ToInt32(await _connector.ExecuteScalarAsync(query));
            return count == 0;
        }

        public static bool ValidatePassword(string password)
        {
            // Проверка длины пароля
            if (password.Length < 6 || password.Length > 20)
                return false;

            // Проверка наличия букв верхнего и нижнего регистра, цифр и специальных символов
            var pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*]).{6,20}$";
            return Regex.IsMatch(password, pattern);
        }

        public static bool ConfirmPassword(string password, string confirmPassword)
        {
            return password == confirmPassword;
        }
    }
}
