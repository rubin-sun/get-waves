using ApiRefactor.Application.Abstractions;
using ApiRefactor.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiRefactor.Application.Queries.GetWaves
{
    public class GetWavesQueryHandler : IGetWavesQueryHandler
    {
        private readonly IWaveQueryRepository _waveQueryRepository;

        public GetWavesQueryHandler(IWaveQueryRepository waveQueryRepository)
        {
            _waveQueryRepository = waveQueryRepository;
        }

        public async Task<Waves> Handle(GetWavesQuery query)
        {
            return await _waveQueryRepository.GetWavesWithPaginationAsync(query.lastWaveDate, query.lastWaveId, query.limit);
        }
    }
}
