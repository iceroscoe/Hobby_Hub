using Hobby_Hub.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Hobby_Hub.Services
{
    public class MockCategoryStrategy : ICategoryStrategy
    {
        public Task<ObservableCollection<Category>> GetCategoriesAsync()
        {
            var categories = new ObservableCollection<Category>
            {
                new Category(1, "Category 1")
                {
                    Interests = new List<Interest>
                    {
                        new Interest(1, "Interest 1.1"),
                        new Interest(2, "Interest 1.2")
                    }
                },
                new Category(2, "Category 2")
                {
                    Interests = new List<Interest>
                    {
                        new Interest(3, "Interest 2.1"),
                        new Interest(4, "Interest 2.2")
                    }
                }
            };

            return Task.FromResult(categories);
        }
    }
}
