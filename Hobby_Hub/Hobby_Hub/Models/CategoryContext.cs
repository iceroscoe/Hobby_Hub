using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using LiteDB;
using Npgsql;

namespace Hobby_Hub.Models
{
    public static class CategoryContext
    {
        private static readonly string connectionString = "Server=93.185.159.1;Port=5432;Database=hobbyhubdb;User Id=postgres;Password=gjRLqyoGsQYr;";

        public static async Task<ObservableCollection<Category>> GetCategoriesAsync()
        {
            var categories = new ObservableCollection<Category>();

            string categoryQuery = "SELECT categoryid, categoryname FROM Category";
            string interestQuery = @"
                SELECT ic.categoryid, i.interestid, i.interestname
                FROM InterestCategory ic
                INNER JOIN Interest i ON ic.interestid = i.interestid
                WHERE ic.categoryid = @CategoryId";

            using (var connection = new NpgsqlConnection(connectionString))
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
