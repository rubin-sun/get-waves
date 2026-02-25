using ApiRefactor.Infrastructure;
using ApiRefactor.Models;

namespace ApiRefactor.Repositories
{
    public class SqliteWaveRepository : IWaveRepository
    {
        private readonly ISqliteConnectionFactory _connectionFactory;

        public SqliteWaveRepository(ISqliteConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public Waves GetAll()
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            using var command = connection.CreateCommand();
            // Get id only since no other columns loaded to Move object.
            command.CommandText = "select id from waves";

            using var reader = command.ExecuteReader();

            var items = new List<Wave>();
            while (reader.Read())
            {
                var id = Guid.Parse(reader["id"].ToString()!);
                // Remove unnecessary data since not used.
                //var name = reader["name"].ToString();
                //var waveDate = DateTime.Parse(reader["wavedate"].ToString()!);
                items.Add(new Wave(id));
            }

            return new Waves { Items = items };
        }

        // Adding db command parameters for security (sql injection)
        public Wave GetById(Guid id)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            using var command = connection.CreateCommand();
            // Use specific column to retrive only necessary data back instead of all columns
            command.CommandText = "select id, name, wavedate from waves where id = $id";
            command.Parameters.AddWithValue("$id", id.ToString());

            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return new Wave(Guid.Empty, null, default);
            }

            return new Wave(
                Guid.Parse(reader["id"].ToString()!),
                reader["name"].ToString(),
                DateTime.Parse(reader["wavedate"].ToString()!));
        }

        // Adding db command parameters for security (sql injection)
        public void Upsert(Wave wave)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            using var existsCommand = connection.CreateCommand();
            existsCommand.CommandText = "select 1 from waves where id = $id";
            existsCommand.Parameters.AddWithValue("$id", wave.Id.ToString());
            var exists = existsCommand.ExecuteScalar() is not null;

            using var saveCommand = connection.CreateCommand();
            if (!exists)
            {
                saveCommand.CommandText = "insert into waves (id, name, wavedate) values ($id, $name, $wavedate)";
            }
            else
            {
                saveCommand.CommandText = "update waves set name = $name, wavedate = $wavedate where id = $id";
            }

            saveCommand.Parameters.AddWithValue("$id", wave.Id.ToString());
            saveCommand.Parameters.AddWithValue("$name", (object?)wave.Name ?? DBNull.Value);
            saveCommand.Parameters.AddWithValue("$wavedate", wave.WaveDate.ToString("O"));
            saveCommand.ExecuteNonQuery();
        }
    }
}
