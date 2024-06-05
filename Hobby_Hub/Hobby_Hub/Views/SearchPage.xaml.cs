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
	public partial class SearchPage : ContentPage
	{
		public SearchPage ()
		{
			InitializeComponent();
			var acceptButton = this.FindByName<Button>("acceptButton");
            var rejectButton = this.FindByName<Button>("rejectButton");

            acceptButton.ImageSource = ImageSource.FromResource("Hobby_Hub.img.accept_button.png");
            rejectButton.ImageSource = ImageSource.FromResource("Hobby_Hub.img.reject_button.png");
        }
    }
}