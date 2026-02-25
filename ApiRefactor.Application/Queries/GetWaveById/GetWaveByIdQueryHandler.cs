using ApiRefactor.Application.Abstractions;
using ApiRefactor.Domain;

namespace ApiRefactor.Application.Queries.GetWaveById
{
    public class GetWaveByIdQueryHandler : IGetWaveByIdQueryHandler
    {
        private readonly IWaveQueryRepository _waveQueryRepository;

        public GetWaveByIdQueryHandler(IWaveQueryRepository waveQueryRepository)
        {
            _waveQueryRepository = waveQueryRepository;
        }

        public async Task<Wave?> Handle(GetWaveByIdQuery query)
        {
            return await _waveQueryRepository.GetWaveByIdAsync(query.Id, true);
        }
    }
}
