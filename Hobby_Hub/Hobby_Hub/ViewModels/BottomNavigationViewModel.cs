using Hobby_Hub.Services;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace Hobby_Hub.ViewModels
{
    class BottomNavigationViewModel
    {
        public ICommand GoToPageCommand { get; }

        public BottomNavigationViewModel()
        {
            GoToPageCommand = new Command<string>(async (page) => await GoToPage(page));
        }

        public async Task GoToPage(string page)
        {
            try
            {
                switch (page)
                {
                    case "SearchPage":
                        await Shell.Current.GoToAsync("SearchPage");
                        break;

                    case "ChatPage":
                        await Shell.Current.GoToAsync("ChatPage");
                        break;

                    case "EventsPage":
                        await Shell.Current.GoToAsync("EventsPage");
                        break;

                    case "ProfilePage":
                        await Shell.Current.GoToAsync("ProfilePage");
                        break;

                    default:
                        break;
                }
            }
            finally { }
        }

    }
}
