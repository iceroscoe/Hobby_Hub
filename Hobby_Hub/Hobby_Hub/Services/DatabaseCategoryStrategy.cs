using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Hobby_Hub.Models;
using Npgsql;

namespace Hobby_Hub.Services
{
    public class DatabaseCategoryStrategy : ICategoryStrategy
    {
        private readonly string _connectionString;

        public DatabaseCategoryStrategy(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<ObservableCollection<Category>> GetCategoriesAsync()
        {
            var categories = new ObservableCollection<Category>();

            string categoryQuery = "SELECT categoryid, categoryname FROM Category";
            string interestQuery = @"
                SELECT ic.categoryid, i.interestid, i.interestname
                FROM InterestCategory ic
                INNER JOIN Interest i ON ic.interestid = i.interestid
                WHERE ic.categoryid = @CategoryId";

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Получение категорий
                using (var categoryCmd = new NpgsqlCommand(categoryQuery, connection))
                {
                    using (var reader = await categoryCmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            categories.Add(new Category(
                                reader.GetInt32(0),
                                reader.GetString(1)
                            ));
                        }
                    }
                }

                // Получение интересов для каждой категории
                foreach (var category in categories)
                {
                    using (var interestCmd = new NpgsqlCommand(interestQuery, connection))
                    {
                        interestCmd.Parameters.AddWithValue("CategoryId", category.CategoryId);

                        using (var reader = await interestCmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                category.Interests.Add(new Interest(
                                    reader.GetInt32(1),
                                    reader.GetString(2)
                                ));
                            }
                        }
                    }
                }
            }

            return categories;
        }
    }
}
