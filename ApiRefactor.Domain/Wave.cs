namespace ApiRefactor.Domain
{
    public class Wave
    {
        public Guid Id { get; private set; }
        public string? Name { get; private set; }
        public DateTime WaveDate { get; private set; }

        public Wave()
        {
            Id = Guid.NewGuid();
            WaveDate = DateTime.Now;
        }

        public Wave(Guid id, string? name, DateTime waveDate)
        {
            Id = id;
            Name = name;
            WaveDate = waveDate;
        }

        public void SetName(string? name)
        {
            Name = name;
        }

        public void SetWaveDate(DateTime waveDate)
        {
            WaveDate = waveDate;
        }
    }
}
