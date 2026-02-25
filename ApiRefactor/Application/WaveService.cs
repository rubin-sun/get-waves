using ApiRefactor.Contracts;
using ApiRefactor.Models;
using ApiRefactor.Repositories;

namespace ApiRefactor.Application
{
    public class WaveService : IWaveService
    {
        private readonly IWaveRepository _waveRepository;

        public WaveService(IWaveRepository waveRepository)
        {
            _waveRepository = waveRepository;
        }

        public Waves GetWaves()
        {
            return _waveRepository.GetAll();
        }

        public Wave GetWaveById(Guid id)
        {
            return _waveRepository.GetById(id);
        }

        public void UpsertWave(WaveUpsertRequest request)
        {
            var wave = request.Id.HasValue && request.Id.Value != Guid.Empty
                ? _waveRepository.GetById(request.Id.Value)
                : new Wave();

            if (wave.Id == Guid.Empty)
            {
                wave = new Wave();
            }

            wave.SetName(request.Name);
            wave.SetWaveDate(request.WaveDate ?? wave.WaveDate);

            _waveRepository.Upsert(wave);
        }
    }
}
