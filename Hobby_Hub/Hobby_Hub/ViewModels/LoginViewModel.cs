using Hobby_Hub.Models;
using Hobby_Hub.Services;
using Hobby_Hub.Views;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace Hobby_Hub.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IDialogService _dialogService;

        private string _login;
        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        private string _password;
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        private bool _isInvalidData;
        public bool IsInvalidData
        {
            get => _isInvalidData;
            set => SetProperty(ref _isInvalidData, value);
        }

        private string _validationMessage;
        public string ValidationMessage
        {
            get => _validationMessage;
            set => SetProperty(ref _validationMessage, value);
        }

        private bool _isPasswordVisible = true;
        public bool IsPasswordVisible
        {
            get => _isPasswordVisible;
            set => SetProperty(ref _isPasswordVisible, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand TogglePasswordVisibilityCommand { get; private set; }
        public ICommand GoToRegisterPageCommand { get; }

        public ICommand GoToForgotPasswordPageCommand { get; }


        public LoginViewModel(IDialogService dialogService)
        {

            LoginCommand = new Command(OnLoginClicked);
            TogglePasswordVisibilityCommand = new Command(TogglePasswordVisibility);
            GoToRegisterPageCommand = new Command(OnRegisterClicked);
            GoToForgotPasswordPageCommand = new Command(OnForgotPasswordClicked);

            _dialogService = dialogService;
        }

        private async void OnLoginClicked()
        {
            try
            {
                User user = await CurrentUser.getInstance(login : Login);
                if (!PasswordHashing.VerifyPassword(Password, user.Password)) throw new InvalidOperationException();

                if (!await AuthenticateUser(user.Email))
                    return;

                if (user.Profile != null)
                {
                    await Shell.Current.GoToAsync("ProfilePage");
                }
                else
                {
                    await Shell.Current.GoToAsync("SetNamePage");
                }

            }
            catch (Exception ex)
            {
                ValidationMessage = "Введен некорректный логин или пароль. Пожалуйста, попробуйте еще раз " + ex.Message;
                IsInvalidData = true;
                return;
            }
        }

        private async Task<bool> AuthenticateUser(string dbEmail)
        {
            try
            {
                var firebase = DependencyService.Get<IFirebaseAuthenticator>();
                var token = await firebase.SignInWithEmailAndPasswordAsync(dbEmail, Password);

                bool isVerified = await firebase.IsCurrentUserEmailVerified();

                if (!isVerified)
                {
                    await firebase.SendEmailVerificationAsync();
                    await _dialogService.DisplayAlert("Потверждение аккаунта", "Похоже, что Вы не подтвердили аккаунт. На Ваш адрес эл. почты было повторно отправлено сообщение для подтверждение аккаунта. Пожалуйста, проверьте Ваш почтовый ящик.", "ОК");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                ValidationMessage = "Произошла ошибка входа: " + ex.Message;
                IsInvalidData = true;
            }
            return false;
        }

        private void TogglePasswordVisibility()
        {
            IsPasswordVisible = !IsPasswordVisible;
        }
        
        private async void OnRegisterClicked()
        {
            await Shell.Current.GoToAsync("RegisterPage");
        }

        private async void OnForgotPasswordClicked()
        {
            await Shell.Current.GoToAsync("ForgotPasswordPage");
        }
    }
}