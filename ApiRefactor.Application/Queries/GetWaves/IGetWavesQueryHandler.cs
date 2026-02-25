using ApiRefactor.Domain;

namespace ApiRefactor.Application.Queries.GetWaves
{
    public interface IGetWavesQueryHandler
    {
        Task<Waves> Handle(GetWavesQuery query);
    }
}
