using Microsoft.Data.Sqlite;

namespace ApiRefactor.Infrastructure
{
    public interface ISqliteConnectionFactory
    {
        SqliteConnection CreateConnection();
    }
}
