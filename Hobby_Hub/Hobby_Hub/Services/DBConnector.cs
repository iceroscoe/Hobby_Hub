using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Hobby_Hub.Models
{
    public class DBConnector
    {
        private string connectionString; // В виде: Server=myServerAddress;Port=myPort;Database=myDataBase;User Id=myUsername;Password=myPassword;

        public DBConnector(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // Метод для выполнения запросов, которые не возвращают набор результатов
        // Возвращает количество строк, затронутых запросом
        public async Task<int> ExecuteNonQueryAsync(string query) 
        {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    using (var cmd = new NpgsqlCommand(query, connection))
                    {
                        return await cmd.ExecuteNonQueryAsync();
                    }
                }
        }

        public async Task<int> ExecuteNonQueryAsync(string query, params NpgsqlParameter[] parameters)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (var cmd = new NpgsqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    return await cmd.ExecuteNonQueryAsync();
                }
            }
        }


        // Метод для выполнения SQL-запросов, которые возвращают единственное значение
        public async Task<object> ExecuteScalarAsync(string query)
        {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    using (var cmd = new NpgsqlCommand(query, connection))
                    {
                        return await cmd.ExecuteScalarAsync();
                    }
                }
        }


        public async Task<object> ExecuteScalarAsync(string query, NpgsqlParameter[] parameters = null)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (var cmd = new NpgsqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    return await cmd.ExecuteScalarAsync();
                }
            }
        }

        // Для выполнения SQL-запросов, которые возвращают набор результатов
        public async Task<NpgsqlDataReader> ExecuteReaderAsync(string query)
        {
            var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();
            var cmd = new NpgsqlCommand(query, connection);
            return await cmd.ExecuteReaderAsync();
        }

        public async Task<NpgsqlDataReader> ExecuteReaderAsync(string query, NpgsqlParameter[] parameters)
        {
            var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();
            var cmd = new NpgsqlCommand(query, connection);
            cmd.Parameters.AddRange(parameters);
            return await cmd.ExecuteReaderAsync(System.Data.CommandBehavior.CloseConnection);
        }
    }
}
