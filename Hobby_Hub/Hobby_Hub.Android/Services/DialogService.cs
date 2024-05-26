using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Hobby_Hub.Droid.Services;
using Hobby_Hub.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

[assembly: Dependency(typeof(DialogService))]
namespace Hobby_Hub.Droid.Services
{
    public class DialogService : IDialogService
    {
        public Task DisplayAlert(string title, string message, string cancel)
        {
            var tcs = new TaskCompletionSource<object>();
            global::Android.App.Application.SynchronizationContext.Post(ignored => {
                var activity = MainActivity.Instance;
                var builder = new AlertDialog.Builder(activity);
                builder.SetMessage(message)
                       .SetTitle(title)
                       .SetPositiveButton(cancel, (sender, e) => tcs.SetResult(null))
                       .Create()
                       .Show();
            }, null);
            return tcs.Task;
        }
    }
}