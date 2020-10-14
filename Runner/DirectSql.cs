using System.Collections.Generic;
using System.Data.SQLite;
using System.Threading;
using System.Threading.Tasks;

namespace Runner
{
    class DirectSql
    {
        private static readonly string connectionStringTemplate = "Data Source={0}; Version=3;";
        private readonly string connectionString;

        public DirectSql(string dbPath)
        {
            connectionString = string.Format(connectionStringTemplate, dbPath);
        }

        public async Task<int> ExecuteNonQueryAsync(string sql, CancellationToken cancellationToken)
        {
            using (var connection = CreateConnection())
            {
                try
                {
                    await connection.OpenAsync(cancellationToken);
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = sql;

                        var result = await command.ExecuteNonQueryAsync(cancellationToken);
                        return result;
                    }
                }
                finally
                {
                    await connection.CloseAsync();
                }
            }
        }

        public async Task<IReadOnlyCollection<(long, T)>> ExecuteQueryAsync<T>(string sql, CancellationToken cancellationToken)
        {
            using (var connection = CreateConnection())
            {
                try
                {
                    await connection.OpenAsync(cancellationToken);
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = sql;

                        var results = new List<(long, T)>();
                        using (var reader = await command.ExecuteReaderAsync(cancellationToken))
                        {
                            while (await reader.ReadAsync(cancellationToken))
                            {
                                var id = reader.GetInt64(0);
                                var value = reader.GetFieldValue<T>(1);
                                results.Add((id, value));
                            }
                        }
                        return results;
                    }
                }
                finally
                {
                    await connection.CloseAsync();
                }
            }
        }

        private SQLiteConnection CreateConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}
