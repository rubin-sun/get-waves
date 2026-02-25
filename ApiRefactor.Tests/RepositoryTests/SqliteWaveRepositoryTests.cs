using ApiRefactor.Infrastructure;
using ApiRefactor.Models;
using ApiRefactor.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ApiRefactor.Tests.RepositoryTests
{
    public class SqliteWaveRepositoryTests : IDisposable
    {
        private readonly string _dbPath;
        private readonly WaveDbContext _dbContext;
        private readonly SqliteWaveRepository _repository;

        public SqliteWaveRepositoryTests()
        {
            _dbPath = Path.Combine(Path.GetTempPath(), $"waves-tests-{Guid.NewGuid():N}.db");
            var dbContextOptions = new DbContextOptionsBuilder<WaveDbContext>()
                .UseSqlite($"Data Source={_dbPath};Pooling=False")
                .Options;

            _dbContext = new WaveDbContext(dbContextOptions);
            _dbContext.Database.EnsureCreated();
            _repository = new SqliteWaveRepository(_dbContext);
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

        public void Dispose()
        {
            _dbContext.Dispose();
            SqliteConnection.ClearAllPools();

            if (File.Exists(_dbPath))
            {
                File.Delete(_dbPath);
            }
        }
    }
}
