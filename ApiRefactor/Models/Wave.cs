using Microsoft.Data.Sqlite;

namespace ApiRefactor.Models;

public class Waves
{
    public List<Wave> Items { get; internal set; }
}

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

    // Moved to SqliteWaveRepository.cs file
    //public Wave(Guid id)
    //{
    //    SqliteConnection connection = SqlConnection.GetSqlConnection();
    //    connection.Open();

    //    var command = connection.CreateCommand();
    //    command.CommandText = "select * from waves where id = '" + id + "'";

    //    SqliteDataReader reader = command.ExecuteReader();
    //    if (reader.Read())
    //    {
    //        Id = Guid.Parse(reader["id"].ToString());
    //        Name = reader["name"].ToString();
    //        WaveDate = DateTime.Parse(reader["wavedate"].ToString());
    //    }

    //    connection.Close();
    //}

    //public void Save()
    //{
    //    SqliteConnection connection = SqlConnection.GetSqlConnection();
    //    connection.Open();

    //    var command = connection.CreateCommand();
    //    var saveCommand = connection.CreateCommand();
    //    command.CommandText = "select * from waves where id = '" + Id + "'";

    //    SqliteDataReader reader = command.ExecuteReader();
    //    if (!reader.Read())
    //    {
    //        saveCommand.CommandText = "insert into waves (id, name, wavedate) values ('" + Id + "', '" + Name + "', '" + WaveDate + "')";
    //    }
    //    else
    //    {
    //        saveCommand.CommandText = "update waves set name = '" + Name + "', wavedate = '" + WaveDate + "' where id = '" + Id + "'";
    //    }

    //    saveCommand.ExecuteNonQuery();

    //    connection.Close();
    //}
}
