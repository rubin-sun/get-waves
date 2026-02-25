using ApiRefactor.Contracts;
using ApiRefactor.Infrastructure;
using ApiRefactor.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiRefactor.Repositories
{
    public class SqliteWaveRepository : IWaveRepository
    {
        private readonly WaveDbContext _dbContext;

        public SqliteWaveRepository(WaveDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Waves GetWavesWithPagination(DateTime? lastWaveDate, int? lastWaveId, int limit)
        {
            int pageSize = limit; // e.g., 50
            int fetchSize = pageSize + 1; // fetch one extra

            var items = _dbContext.Waves
                .Where(w => lastWaveDate == null
                         || w.WaveDate > lastWaveDate
                         || (w.WaveDate == lastWaveDate && w.Id.CompareTo(lastWaveId) > 0))
                .OrderBy(w => w.WaveDate)
                .ThenBy(w => w.Id)
                .Take(fetchSize)
                .ToList();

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

        public Wave GetById(Guid id)
        {
            var wave = _dbContext.Waves
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == id);

            if (wave is null)
            {
                return new Wave(Guid.Empty, null, default);
            }

            return wave;
        }

        public void Upsert(Wave wave)
        {
            var existing = _dbContext.Waves.FirstOrDefault(x => x.Id == wave.Id);
            if (existing is null)
            {
                _dbContext.Waves.Add(new Wave(wave.Id, wave.Name, wave.WaveDate));
            }
            else
            {
                existing.SetName(wave.Name);
                existing.SetWaveDate(wave.WaveDate);
            }

            _dbContext.SaveChanges();
        }
    }
}
