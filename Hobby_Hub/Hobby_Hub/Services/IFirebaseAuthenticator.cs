using Firebase.Database.Extensions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Hobby_Hub.Services
{
    public interface IFirebaseAuthenticator
    {
        Task<string> CreateUserWithEmailAndPasswordAsync(string email, string password);
        Task<string> SignInWithEmailAndPasswordAsync(string email, string password);
        Task SendEmailVerificationAsync();
        Task<bool> IsCurrentUserEmailVerified();
    }
}
