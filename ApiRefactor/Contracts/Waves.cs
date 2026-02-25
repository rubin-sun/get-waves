using ApiRefactor.Models;

namespace ApiRefactor.Contracts
{
    public class Waves
    {
        public List<Wave> Items { get; internal set; }
        public Guid? LastWaveId { get; internal set; }
        public DateTime? LastWaveDate { get; internal set; }
        public bool HasMore { get; internal set; } = false;
    }
}
