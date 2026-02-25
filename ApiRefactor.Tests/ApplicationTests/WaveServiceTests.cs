using ApiRefactor.Application;
using ApiRefactor.Contracts;
using ApiRefactor.Models;
using ApiRefactor.Repositories;

namespace ApiRefactor.Tests.ApplicationTests
{
    public class WaveServiceTests
    {
        [Fact]
        public void GetWaves_ReturnsRepositoryResult()
        {
            var expected = new Waves
            {
                Items = [new Wave(Guid.NewGuid(), "A", new DateTime(2026, 1, 1))]
            };
            var repository = new FakeWaveRepository { WavesResult = expected };
            var service = new WaveService(repository);

            var result = service.GetWavesWithPagination(null, null, 1);

            Assert.Same(expected, result);
        }

        [Fact]
        public void GetWaveById_ReturnsRepositoryResult()
        {
            var id = Guid.NewGuid();
            var expected = new Wave(id, "Test", new DateTime(2026, 2, 25));
            var repository = new FakeWaveRepository { GetByIdResult = expected };
            var service = new WaveService(repository);

            var result = service.GetWaveById(id);

            Assert.Same(expected, result);
        }

        [Fact]
        public void UpsertWave_WithExistingId_UpdatesExistingWaveAndSaves()
        {
            var existingId = Guid.NewGuid();
            var existing = new Wave(existingId, "Old", new DateTime(2026, 1, 1));
            var repository = new FakeWaveRepository { GetByIdResult = existing };
            var service = new WaveService(repository);

            service.UpsertWave(new UpsertWaveCommand
            {
                Id = existingId,
                Name = "Updated",
                WaveDate = new DateTime(2026, 4, 4)
            });

            Assert.NotNull(repository.UpsertedWave);
            Assert.Equal(existingId, repository.UpsertedWave!.Id);
            Assert.Equal("Updated", repository.UpsertedWave.Name);
            Assert.Equal(new DateTime(2026, 4, 4), repository.UpsertedWave.WaveDate);
        }

        [Fact]
        public void UpsertWave_WithMissingId_CreatesNewWave()
        {
            var repository = new FakeWaveRepository
            {
                GetByIdResult = null
            };
            var service = new WaveService(repository);

            service.UpsertWave(new UpsertWaveCommand
            {
                Id = Guid.NewGuid(),
                Name = "Fallback"
            });

            Assert.NotNull(repository.UpsertedWave);
            Assert.NotEqual(Guid.Empty, repository.UpsertedWave!.Id);
            Assert.Equal("Fallback", repository.UpsertedWave.Name);
        }

        private sealed class FakeWaveRepository : IWaveRepository
        {
            public Waves WavesResult { get; set; } = new();
            public Wave GetByIdResult { get; set; } = new(Guid.Empty, null, default);
            public Wave? UpsertedWave { get; private set; }

            public Waves GetWavesWithPagination(DateTime? lastWaveDate, int? lastWaveId, int limit) => WavesResult;

            public Wave GetById(Guid id) => GetByIdResult;

            public void Upsert(Wave wave)
            {
                UpsertedWave = wave;
            }
        }
    }
}
