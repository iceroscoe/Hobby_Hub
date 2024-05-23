using System.Threading.Tasks;

namespace Hobby_Hub.Models
{
    public class CurrentUser
    {
        private static User _instance;

        private CurrentUser() { }


        public static async Task<User> getInstance(string email = null, string login = null, string password = null, string confirmPassword = null)
        {
            if (_instance == null && email != null && login != null && password != null && confirmPassword != null)
            {
                _instance = await User.CreateUser(email, login, password, confirmPassword);
            }

            return _instance;
        }
    }
}
