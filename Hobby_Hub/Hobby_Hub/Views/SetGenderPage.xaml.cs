using Hobby_Hub.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Hobby_Hub.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SetGenderPage : ContentPage
    {
        public SetGenderPage()
        {
            InitializeComponent();
            Shell.SetFlyoutBehavior(this, FlyoutBehavior.Disabled);
            BindingContext = App.profileInfoViewModel;
        }
    }
}