using ApiRefactor.Application.Abstractions;
using ApiRefactor.Application.Commands.UpsertWave;
using ApiRefactor.Application.Queries.GetWaveById;
using ApiRefactor.Application.Queries.GetWaves;
using ApiRefactor.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ApiRefactor.Tests.CqrsHandlersTests
{
    public class WaveCqrsHandlersTests
    {
        [Fact]
        public async Task GetWavesQueryHandler_ReturnsRepositoryResult()
        {
            var expected = new Waves
            {
                Items = [new Wave(Guid.NewGuid(), "A", new DateTime(2026, 1, 1))]
            };
            var repository = new FakeWaveRepository { WavesResult = expected };
            var handler = new GetWavesQueryHandler(repository);

            var result = await handler.Handle(new GetWavesQuery(null, null, 1));

            Assert.Same(expected, result);
        }

        [Fact]
        public async Task GetWaveByIdQueryHandler_ReturnsRepositoryResult()
        {
            var id = Guid.NewGuid();
            var expected = new Wave(id, "Test", new DateTime(2026, 2, 2));
            var repository = new FakeWaveRepository { GetByIdResult = expected };
            var handler = new GetWaveByIdQueryHandler(repository);

            var result = await handler.Handle(new GetWaveByIdQuery(id));

            Assert.Same(expected, result);
        }

        [Fact]
        public async Task GetWaveByIdQueryHandler_WhenMissing_ReturnsNull()
        {
            var repository = new FakeWaveRepository { GetByIdResult = null };
            var handler = new GetWaveByIdQueryHandler(repository);

            var result = await handler.Handle(new GetWaveByIdQuery(Guid.NewGuid()));

            Assert.Null(result);
        }

        [Fact]
        public async Task UpsertWaveCommandHandler_WithoutId_CreatesAndSavesNewWave()
        {
            var repository = new FakeWaveRepository();
            var handler = new UpsertWaveCommandHandler(repository, repository);
            var command = new UpsertWaveCommand
            {
                Name = "Created Wave",
                WaveDate = new DateTime(2026, 3, 3)
            };

            await handler.Handle(command);

            Assert.NotNull(repository.UpsertedWave);
            Assert.NotEqual(Guid.Empty, repository.UpsertedWave!.Id);
            Assert.Equal("Created Wave", repository.UpsertedWave.Name);
            Assert.Equal(new DateTime(2026, 3, 3), repository.UpsertedWave.WaveDate);
        }

        [Fact]
        public async Task UpsertWaveCommandHandler_WithExistingId_UpdatesExistingWaveAndSaves()
        {
            var existingId = Guid.NewGuid();
            var existing = new Wave(existingId, "Old", new DateTime(2026, 1, 1));
            var repository = new FakeWaveRepository { GetByIdResult = existing };
            var handler = new UpsertWaveCommandHandler(repository, repository);

            await handler.Handle(new UpsertWaveCommand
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
        public async Task UpsertWaveCommandHandler_WithMissingId_CreatesNewWave()
        {
            var repository = new FakeWaveRepository
            {
                GetByIdResult = null
            };
            var handler = new UpsertWaveCommandHandler(repository, repository);

            await handler.Handle(new UpsertWaveCommand
            {
                Id = Guid.NewGuid(),
                Name = "Fallback"
            });

            Assert.NotNull(repository.UpsertedWave);
            Assert.NotEqual(Guid.Empty, repository.UpsertedWave!.Id);
            Assert.Equal("Fallback", repository.UpsertedWave.Name);
        }

        private sealed class FakeWaveRepository : IWaveQueryRepository, IWaveCommandRepository
        {
            public Waves WavesResult { get; set; } = new();
            public Wave? GetByIdResult { get; set; }
            public Wave? UpsertedWave { get; private set; }

            public async Task<Waves> GetWavesWithPaginationAsync(DateTime? lastWaveDate, Guid? lastWaveId, int limit) => WavesResult;

            public async Task<Wave?> GetWaveByIdAsync(Guid id, bool readOnly = false) => GetByIdResult;

            public async Task UpsertAsync(Wave wave)
            {
                UpsertedWave = wave;
            }
        }
    }
}
