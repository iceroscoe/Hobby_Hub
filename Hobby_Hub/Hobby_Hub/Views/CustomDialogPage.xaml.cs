using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;
using Xamarin.Forms.Xaml;
using Hobby_Hub.Views;

namespace Hobby_Hub.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CustomDialogPage : ContentPage
    {
        private TaskCompletionSource<bool> _taskCompletionSource;
        public CustomDialogPage(string dialogTitle, string message, string buttonText)
        {
            InitializeComponent();

            TitleLabel.Text = dialogTitle;
            MessageLabel.Text = message;
            OKButton.Text = buttonText;
        }
        public Task<bool> WaitForOKButtonAsync()
        {
            _taskCompletionSource = new TaskCompletionSource<bool>();
            return _taskCompletionSource.Task;
        }

        private async void OnOKButtonClicked(object sender, EventArgs e)
        {
            _taskCompletionSource.SetResult(true);
            await Navigation.PopModalAsync();
        }
    }
}