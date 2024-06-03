using Hobby_Hub.Models;
using Hobby_Hub.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.PancakeView;
using Xamarin.Forms.Xaml;

namespace Hobby_Hub.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class SetInterestsPage : ContentPage
	{
		public SetInterestsPage ()
		{
			InitializeComponent ();
            Shell.SetFlyoutBehavior(this, FlyoutBehavior.Disabled);
            BindingContext = App.profileInfoViewModel;
            //    var collectionView = new CollectionView
            //    {
            //        ItemTemplate = new DataTemplate(() =>
            //        {
            //            var categoryNameLabel = new Label();
            //            categoryNameLabel.SetBinding(Label.TextProperty, "CategoryName");

            //            var interestsCollectionView = new CollectionView
            //            {
            //                ItemTemplate = new DataTemplate(() =>
            //                {
            //                    var interestNameLabel = new Label();
            //                    interestNameLabel.SetBinding(Label.TextProperty, "InterestName");
            //                    return new ContentView { Content = interestNameLabel };
            //                })
            //            };

            //            return new StackLayout { Children = { categoryNameLabel, interestsCollectionView } };
            //        })
            //    };

            //    Content = collectionView;

            //    LoadCategoriesAsync();
            //}
            //private async Task LoadCategoriesAsync()
            //{
            //    var categories = await CategoryContext.GetCategoriesAsync();
            //    ((CollectionView)Content).ItemsSource = categories;
        }

    }
}