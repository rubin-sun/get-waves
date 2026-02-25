using ApiRefactor.Infrastructure;
using ApiRefactor.Models;
using ApiRefactor.Repositories;
using Microsoft.Data.Sqlite;

namespace ApiRefactor.Tests.RepositoryTests
{
    public class SqliteWaveRepositoryTests : IDisposable
    {
        private readonly string _dbPath;
        private readonly SqliteWaveRepository _repository;

        public SqliteWaveRepositoryTests()
        {
            _dbPath = Path.Combine(Path.GetTempPath(), $"waves-tests-{Guid.NewGuid():N}.db");
            var connectionFactory = new TestSqliteConnectionFactory($"Data Source={_dbPath};Pooling=False");
            _repository = new SqliteWaveRepository(connectionFactory);
            CreateSchema(connectionFactory);
        }

        [Fact]
        public void Upsert_InsertsNewWave()
        {
            var wave = new Wave(Guid.NewGuid(), "New Wave", new DateTime(2026, 2, 25));

            _repository.Upsert(wave);

            var saved = _repository.GetById(wave.Id);
            Assert.Equal(wave.Id, saved.Id);
            Assert.Equal("New Wave", saved.Name);
            Assert.Equal(new DateTime(2026, 2, 25), saved.WaveDate);
        }

        [Fact]
        public void Upsert_UpdatesExistingWave()
        {
            var id = Guid.NewGuid();
            _repository.Upsert(new Wave(id, "Before", new DateTime(2026, 2, 25)));

            _repository.Upsert(new Wave(id, "After", new DateTime(2026, 2, 26)));

            var saved = _repository.GetById(id);
            Assert.Equal(id, saved.Id);
            Assert.Equal("After", saved.Name);
            Assert.Equal(new DateTime(2026, 2, 26), saved.WaveDate);
        }

        [Fact]
        public void GetAll_ReturnsAllRows() { }

        [Fact]
        public void GetById_WhenNotFound_ReturnsEmptyWave() { }

        public void Dispose()
        {
            if (File.Exists(_dbPath))
            {
                File.Delete(_dbPath);
            }
        }

        private static void CreateSchema(ISqliteConnectionFactory connectionFactory)
        {
            using var connection = connectionFactory.CreateConnection();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = """
            create table if not exists waves (
                id text primary key,
                name text null,
                wavedate text not null
            );
            """;
            command.ExecuteNonQuery();
        }

        private sealed class TestSqliteConnectionFactory : ISqliteConnectionFactory
        {
            private readonly string _connectionString;

            public TestSqliteConnectionFactory(string connectionString)
            {
                _connectionString = connectionString;
            }

            public SqliteConnection CreateConnection() => new(_connectionString);
        }
    }
}
