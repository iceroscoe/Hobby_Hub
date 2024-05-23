using System;
using System.Collections.Generic;
using System.Text;
using BCrypt.Net;

namespace Hobby_Hub.Models
{
    public class PasswordHashing
    {
        // Шифрует пароль
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, BCrypt.Net.BCrypt.GenerateSalt());
        }

        // Сверяет пароль в обычном виде с зашифрованным
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
