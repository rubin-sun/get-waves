using ApiRefactor.Models;

namespace ApiRefactor.Repositories
{
    public interface IWaveRepository
    {
        Waves GetAll();
        Wave GetById(Guid id);
        void Upsert(Wave wave);
    }
}
