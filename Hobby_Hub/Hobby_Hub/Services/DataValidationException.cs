using System;

namespace Hobby_Hub.Services
{
    public class DataValidationException : Exception
    {
        public DataValidationException(string message) : base(message) { }

        public static DataValidationException InvalidLogin()
        {
            return new DataValidationException("Пользователь с таким именем уже существует");
        }

        public static DataValidationException InvalidPassword()
        {
            return new DataValidationException("Пароль должен содержать:\n\t• От 6 до 20 символов\n\t• Латинские буквы верхнего (A-Z) и нижнего (a-z) регистра\n\t• Цифры (0-9)\n\t• Специальные символы (!@#$%^&*)");
        }

        public static DataValidationException InvalidEmail()
        {
            return new DataValidationException("Введен некорректный адрес электронной почты");
        }

        public static DataValidationException PasswordsDoNotMatch()
        {
            return new DataValidationException("Введенные пароли не совпадают");
        }

        public static DataValidationException NullName()
        {
            return new DataValidationException("Поле \"Имя\" не должно оставаться пустым.");
        }

        public static DataValidationException NullAge()
        {
            return new DataValidationException("Поле \"Возраст\" не должно оставаться пустым.");
        }

        public static DataValidationException NullGender()
        {
            return new DataValidationException("Необходимо указать пол.");
        }

        public static DataValidationException NullCity()
        {
            return new DataValidationException("Необходимо указать город.");
        }

        public static DataValidationException NullInterests()
        {
            return new DataValidationException("Необходимо выбрать хотя бы один интерес.");
        }
    }
}
