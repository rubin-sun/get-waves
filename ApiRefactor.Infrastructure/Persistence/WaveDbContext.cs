using ApiRefactor.Domain;
using Microsoft.EntityFrameworkCore;

namespace ApiRefactor.Infrastructure.Persistence
{
    public class WaveDbContext : DbContext
    {
        public WaveDbContext(DbContextOptions<WaveDbContext> options) : base(options)
        {
        }

        public DbSet<Wave> Waves => Set<Wave>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Wave>(entity =>
            {
                entity.ToTable("waves");
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                    .HasColumnName("id")
                    .HasConversion(v => v.ToString(), v => Guid.Parse(v));

                entity.Property(x => x.Name)
                    .HasColumnName("name");

                entity.Property(x => x.WaveDate)
                    .HasColumnName("wavedate")
                    .HasConversion(v => v.ToString("O"), v => DateTime.Parse(v));

                // Index for improve query performance of GetWaves
                entity.HasIndex(w => new { w.WaveDate, w.Id }).HasDatabaseName("IX_Waves_WaveDate_WaveId");
            });
        }
    }
}
