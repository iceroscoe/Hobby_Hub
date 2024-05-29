using Hobby_Hub.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Hobby_Hub.Services
{
    public interface ICategoryStrategy
    {
        Task<ObservableCollection<Category>> GetCategoriesAsync();
    }
}
