namespace ApiRefactor.Contracts
{
    public class WaveUpsertRequest
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public DateTime? WaveDate { get; set; }
    }
}
