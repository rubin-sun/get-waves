using ApiRefactor.Application.Abstractions;
using ApiRefactor.Domain;

namespace ApiRefactor.Application.Commands.UpsertWave
{
    public class UpsertWaveCommandHandler : IUpsertWaveCommandHandler
    {
        private readonly IWaveQueryRepository _waveQueryRepository;
        private readonly IWaveCommandRepository _waveCommandRepository;

        public UpsertWaveCommandHandler(
            IWaveQueryRepository waveQueryRepository,
            IWaveCommandRepository waveCommandRepository)
        {
            _waveQueryRepository = waveQueryRepository;
            _waveCommandRepository = waveCommandRepository;
        }

        public async Task Handle(UpsertWaveCommand command)
        {
            var wave = command.Id.HasValue && command.Id.Value != Guid.Empty
                ? await _waveQueryRepository.GetWaveByIdAsync(command.Id.Value)
                : new Wave();

            if (wave is null)
            {
                wave = new Wave();
            }

            wave.SetName(command.Name);
            wave.SetWaveDate(command.WaveDate ?? wave.WaveDate);

            await _waveCommandRepository.UpsertAsync(wave);
        }
    }
}
