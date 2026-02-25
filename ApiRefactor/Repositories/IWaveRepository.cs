using ApiRefactor.Contracts;
using ApiRefactor.Models;

namespace ApiRefactor.Repositories
{
    public interface IWaveRepository
    {
        Waves GetWavesWithPagination(DateTime? lastWaveDate, int? lastWaveId, int limit);
        Wave? GetById(Guid id);
        void Upsert(Wave wave);
    }
}
