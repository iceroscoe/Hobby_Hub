using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Hobby_Hub.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PreviewPage : ContentPage
    {
        public PreviewPage()
        {
            InitializeComponent();
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await AnimateLogoAndLabel();
        }
        private async Task AnimateLogoAndLabel()
        {
            logoImage.Source = ImageSource.FromResource("Hobby_Hub.splash_logo.png");

            // Анимация для изображения
            await Task.WhenAll(
              logoImage.FadeTo(1, 2000), // Проявление изображения
              logoLabel.FadeTo(1, 2000)  // Проявление текста
            );
            await Task.Delay(1000);

            await logoImage.FadeTo(0.5, 1000);
            await logoImage.FadeTo(1, 1000);
            await logoImage.FadeTo(0.5, 1000);
            await logoImage.FadeTo(1, 1000); 

            await Task.Delay(2000);
            await Shell.Current.GoToAsync("LoginPage");
        }
    }
}