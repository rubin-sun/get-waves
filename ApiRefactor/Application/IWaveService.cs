using ApiRefactor.Contracts;
using ApiRefactor.Models;

namespace ApiRefactor.Application
{
    public interface IWaveService
    {
        Waves GetWaves();
        Wave GetWaveById(Guid id);
        void UpsertWave(WaveUpsertRequest request);
    }
}
