using Hobby_Hub.Models;
using Hobby_Hub.Services;
using Hobby_Hub.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace Hobby_Hub.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly IDialogService _dialogService;

        //public event PropertyChangedEventHandler PropertyChanged;

        private string _email;
        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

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

        private bool _isPasswordVisible = true;
        public bool IsPasswordVisible
        {
            get => _isPasswordVisible;
            set => SetProperty(ref _isPasswordVisible, value);
        }

        private string _confirmPassword;
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        private bool _isConfirmPasswordVisible = true;
        public bool IsConfirmPasswordVisible
        {
            get => _isConfirmPasswordVisible;
            set => SetProperty(ref _isConfirmPasswordVisible, value);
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

        public ICommand RegisterCommand { get; private set; }
        public ICommand TogglePasswordVisibilityCommand { get; private set; }
        public ICommand ToggleConfirmPasswordVisibilityCommand { get; private set; }

        public RegisterViewModel(IDialogService dialogService)
        {
            RegisterCommand = new Command(OnRegisterClicked);
            TogglePasswordVisibilityCommand = new Command(TogglePasswordVisibility);
            ToggleConfirmPasswordVisibilityCommand = new Command(ToggleConfirmPasswordVisibility);
            _dialogService = dialogService;
        }

        private async void OnRegisterClicked(object obj)
        {
            if (!await RegisterUser())
                return;

            await Shell.Current.GoToAsync("LoginPage");
        }

        private async Task<bool> RegisterUser()
        {
            try
            {
                var firebase = DependencyService.Get<IFirebaseAuthenticator>();

                User newUser = await User.CreateUser(Email.ToLower(), Login, Password, ConfirmPassword);
                var token = await firebase.CreateUserWithEmailAndPasswordAsync(Email.ToLower(), Password);

                await firebase.SendEmailVerificationAsync();
                await _dialogService.DisplayAlert("Потверждение аккаунта", "На Ваш адрес эл. почты было отправлено сообщение для подтверждение аккаунта. Пожалуйста, проверьте Ваш почтовый ящик.", "ОК");

                return true;
            }
            catch (DataValidationException ex)
            {
                ValidationMessage = ex.Message;
                IsInvalidData = true;
            } 
            catch (Exception ex)
            {
                ValidationMessage = "При регистрации произошла непредвиденная ошибка: " + ex.Message;
                IsInvalidData = true;
            }
            return false;
        }

        private void TogglePasswordVisibility()
        {
            IsPasswordVisible = !IsPasswordVisible;
        }

        private void ToggleConfirmPasswordVisibility()
        {
            IsConfirmPasswordVisible = !IsConfirmPasswordVisible;
        }
        //protected virtual void OnPropertyChanged(string propertyName)
        //{
        //    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        //}

        //private void SetProperty<T>(ref T field, T value, [System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        //{
        //    if (!EqualityComparer<T>.Default.Equals(field, value))
        //    {
        //        field = value;
        //        OnPropertyChanged(propertyName);
        //    }
        //}
    }
}
