using ApiRefactor.Contracts;
using ApiRefactor.Models;
using ApiRefactor.Repositories;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace ApiRefactor.Application
{
    public class WaveService : IWaveService
    {
        private readonly IWaveRepository _waveRepository;

        public WaveService(IWaveRepository waveRepository)
        {
            _waveRepository = waveRepository;
        }

        public Waves GetWavesWithPagination(DateTime? lastWaveDate, int? lastWaveId, int limit)
        {
            return _waveRepository.GetWavesWithPagination(lastWaveDate, lastWaveId, limit);
        }

        public Wave? GetWaveById(Guid id)
        {
            return _waveRepository.GetById(id);
        }

        public void UpsertWave(UpsertWaveCommand command)
        {
            var wave = command.Id.HasValue && command.Id.Value != Guid.Empty
                ? _waveRepository.GetById(command.Id.Value)
                : new Wave();

            if (wave is null)
            {
                wave = new Wave();
            }

            wave.SetName(command.Name);
            wave.SetWaveDate(command.WaveDate ?? wave.WaveDate);

            _waveRepository.Upsert(wave);
        }
    }
}
