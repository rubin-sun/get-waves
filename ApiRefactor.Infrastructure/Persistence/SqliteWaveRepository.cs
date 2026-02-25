using ApiRefactor.Application.Abstractions;
using ApiRefactor.Domain;
using Microsoft.EntityFrameworkCore;

namespace ApiRefactor.Infrastructure.Persistence
{
    public class SqliteWaveRepository : IWaveQueryRepository, IWaveCommandRepository
    {
        private readonly WaveDbContext _dbContext;

        public SqliteWaveRepository(WaveDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Waves> GetWavesWithPaginationAsync(DateTime? lastWaveDate, Guid? lastWaveId, int limit)
        {
            int pageSize = limit; // e.g., 50
            int fetchSize = pageSize + 1; // fetch one extra

            var items = await _dbContext.Waves
                .AsNoTracking()
                .Where(w => lastWaveDate == null
                         || w.WaveDate > lastWaveDate
                         || (w.WaveDate == lastWaveDate && w.Id > lastWaveId))
                .OrderBy(w => w.WaveDate)
                .ThenBy(w => w.Id)
                .Take(fetchSize)
                .ToListAsync();

            if (!items.Any())
            {
                return new Waves();
            }

            bool hasMore = items.Count() > pageSize;
            var wavesToRetrun = items.Take(pageSize).ToList();

            var response = new Waves { Items = wavesToRetrun };
            if (hasMore)
            {
                Wave lastWave = wavesToRetrun?.LastOrDefault();
                response.LastWaveDate = lastWave.WaveDate;
                response.LastWaveId = lastWave.Id;
                response.HasMore = hasMore;
            }

            return response;
        }

        public async Task<Wave?> GetWaveByIdAsync(Guid id, bool readOnly = false)
        {
            IQueryable<Wave> query = _dbContext.Waves;

            if (readOnly)
            {
                query = query.AsNoTracking();
            }

            return await query.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpsertAsync(Wave wave)
        {
            var existing = await _dbContext.Waves.FirstOrDefaultAsync(x => x.Id == wave.Id);
            if (existing is null)
            {
                _dbContext.Waves.Add(new Wave(wave.Id, wave.Name, wave.WaveDate));
            }
            else
            {
                existing.SetName(wave.Name);
                existing.SetWaveDate(wave.WaveDate);
            }

            await _dbContext.SaveChangesAsync();
        }
    }
}
