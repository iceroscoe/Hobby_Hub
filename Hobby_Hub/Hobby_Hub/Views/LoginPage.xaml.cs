using Hobby_Hub.ViewModels;
using Hobby_Hub.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Hobby_Hub.Models;

namespace Hobby_Hub.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginPage : ContentPage
    {

        public LoginPage()
        {
            InitializeComponent();
            Shell.SetFlyoutBehavior(this, FlyoutBehavior.Disabled);

            //var dbQuery = new DBQuery("Server=93.185.159.1;Port=5432;Database=hobbyhubdb;User Id=postgres;Password=gjRLqyoGsQYr;");

            BindingContext = new LoginViewModel(DependencyService.Get<IDialogService>());
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            var viewModel = (LoginViewModel)BindingContext;

            viewModel.ValidationMessage = "";
            viewModel.IsInvalidData = false;
        }
    }
}