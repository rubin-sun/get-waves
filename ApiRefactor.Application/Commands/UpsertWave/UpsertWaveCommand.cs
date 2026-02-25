namespace ApiRefactor.Application.Commands.UpsertWave
{
    public class UpsertWaveCommand
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public DateTime? WaveDate { get; set; }
    }
}
