using Microsoft.Data.Sqlite;

namespace ApiRefactor.Models;
public class Wave
{
    // Changing set to private set and adding functions (SetName, SetWaveDate) for providing more control on data manipulation
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime WaveDate { get; private set; }

    public Wave()
    {
        Id = Guid.NewGuid();
        WaveDate = DateTime.Now;
    }
    public Wave(Guid id)
    {
        Id = id;
    }

    public Wave(Guid id, string name, DateTime waveDate)
    {
        Id = id;
        Name = name;
        WaveDate = waveDate;
    }

    public void SetName(string name)
    {
        Name = name;
    }

    public void SetWaveDate(DateTime waveDate)
    {
        WaveDate = waveDate;
    }
}
