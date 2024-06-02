using Hobby_Hub.Models;
using Hobby_Hub.ViewModels;
using System;
using System.Collections.Generic;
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
        int selectedInterest;

        private void OnInterestTapped(object sender, EventArgs e)
        {
            

            var view = sender as PancakeView;
            if (view != null)
            {
                // Toggle the background and text color
                var label = view.Content as Label;
                if (view.BackgroundColor == Color.White)
                {
                    if (selectedInterest < 5)
                    {
                        selectedInterest++;
                        view.BackgroundColor = Color.Black;
                        if (label != null)
                            label.TextColor = Color.White;
                    }
                }
                else
                {
                    selectedInterest--;
                    view.BackgroundColor = Color.White;
                    if (label != null)
                        label.TextColor = Color.Black;
                }
            }
        }

    }
}