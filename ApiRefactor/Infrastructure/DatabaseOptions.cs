namespace ApiRefactor.Infrastructure
{
    public class DatabaseOptions
    {
        public const string SectionName = "Database";
        public string ConnectionString { get; set; } = string.Empty;
    }
}
