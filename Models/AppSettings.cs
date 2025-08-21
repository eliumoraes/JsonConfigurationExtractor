namespace JsonConfigurationExtractor.Models;

public class AppSettings
{
    public DatabaseConnection DatabaseConnection { get; set; } = new();
}

public class DatabaseConnection
{
    public string ConnectionString { get; set; } = string.Empty;
}
