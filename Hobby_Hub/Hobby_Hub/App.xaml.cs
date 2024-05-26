using Xamarin.Forms;
using Hobby_Hub.Views;
using Hobby_Hub.ViewModels;

namespace Hobby_Hub
{
    public partial class App : Application
    {
        public static SetProfileInfoViewModel profileInfoViewModel = new SetProfileInfoViewModel();
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();

        }
    }
}