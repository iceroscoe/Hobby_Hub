using Hobby_Hub.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Hobby_Hub.Services;
using Hobby_Hub.Models;

namespace Hobby_Hub.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
            Shell.SetFlyoutBehavior(this, FlyoutBehavior.Disabled);

            this.BindingContext = new RegisterViewModel(DependencyService.Get<IDialogService>());

        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            var viewModel = (RegisterViewModel)BindingContext;

            viewModel.ValidationMessage = "";
            viewModel.IsInvalidData = false;
        }

    }
}