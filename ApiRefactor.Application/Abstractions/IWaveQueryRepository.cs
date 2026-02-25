using ApiRefactor.Domain;

namespace ApiRefactor.Application.Abstractions
{
    public interface IWaveQueryRepository
    {
        Task<Waves> GetWavesWithPaginationAsync(DateTime? lastWaveDate, Guid? lastWaveId, int limit);
        Task<Wave?> GetWaveByIdAsync(Guid id, bool readOnly = false);
    }
}
