
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Firebase.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xamarin.Forms;
using Hobby_Hub.Droid;
using Hobby_Hub.Services;
using System.Threading.Tasks;
using Firebase.Database.Query;
using Hobby_Hub.Droid.Services;

[assembly: Dependency(typeof(FirebaseAuthenticator))]
namespace Hobby_Hub.Droid.Services
{
    public class FirebaseAuthenticator : IFirebaseAuthenticator
    {
        public async Task<string> CreateUserWithEmailAndPasswordAsync(string email, string password)
        {
            var authResult = await FirebaseAuth.Instance.CreateUserWithEmailAndPasswordAsync(email, password);

            var getTokenResult = await authResult.User.GetIdTokenAsync(false);
            return getTokenResult.Token;
        }

        public async Task<string> SignInWithEmailAndPasswordAsync(string email, string password)
        {
            var authResult = await FirebaseAuth.Instance.SignInWithEmailAndPasswordAsync(email, password);

            var getTokenResult = await authResult.User.GetIdTokenAsync(false);
            return getTokenResult.Token;
        }

        public async Task SendEmailVerificationAsync()
        {
            await FirebaseAuth.Instance.CurrentUser.SendEmailVerificationAsync(ActionCodeSettings.NewBuilder().Build());
        }

        public async Task<bool> IsCurrentUserEmailVerified()
        {
            await FirebaseAuth.Instance.CurrentUser.ReloadAsync();

            return FirebaseAuth.Instance.CurrentUser.IsEmailVerified;
        }
    }
}
