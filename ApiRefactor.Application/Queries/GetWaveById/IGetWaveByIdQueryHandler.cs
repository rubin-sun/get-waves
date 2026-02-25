using ApiRefactor.Domain;

namespace ApiRefactor.Application.Queries.GetWaveById
{
    public interface IGetWaveByIdQueryHandler
    {
        Task<Wave?> Handle(GetWaveByIdQuery query);
    }
}
