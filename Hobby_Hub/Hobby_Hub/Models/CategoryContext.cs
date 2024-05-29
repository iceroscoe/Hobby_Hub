using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Hobby_Hub.Services;

namespace Hobby_Hub.Models
{
    public class CategoryContext
    {
        private static readonly ICategoryStrategy _categoryStrategy;

/*        public CategoryContext(ICategoryStrategy categoryStrategy)
        {
            _categoryStrategy = categoryStrategy;
        }*/

        public static Task<ObservableCollection<Category>> GetCategoriesAsync()
        {
            return _categoryStrategy.GetCategoriesAsync();
        }
    }
}
