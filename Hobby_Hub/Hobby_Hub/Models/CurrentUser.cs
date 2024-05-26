using System.Threading.Tasks;

namespace Hobby_Hub.Models
{
    public class CurrentUser
    {
        private static User _instance;

        private CurrentUser() { }


        public static async Task<User> getInstance(string login = null)
        {
            if (_instance == null && login != null)
            {
                _instance = await User.getUserByLogin(login);
            }

            return _instance;
        }
    }
}
