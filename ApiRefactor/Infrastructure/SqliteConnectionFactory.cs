using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;

namespace ApiRefactor.Infrastructure
{
    public class SqliteConnectionFactory : ISqliteConnectionFactory
    {
        private readonly string _connectionString;

        public SqliteConnectionFactory(IOptions<DatabaseOptions> options)
        {
            _connectionString = options.Value.ConnectionString;

            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException("Database connection string is not configured.");
            }
        }

        public SqliteConnection CreateConnection()
        {
            return new SqliteConnection(_connectionString);
        }
    }
}
