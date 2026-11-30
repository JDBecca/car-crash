using Godot;
using MySqlConnector;

namespace CarCrash;

public sealed class DatabaseSettings : IConfigSection
{
    public string SectionName => "Database";

    public string Server { get; private set; } = "localhost";
    public uint Port { get; private set; } = 3306;
    public string Name { get; private set; } = "game_db";
    public string User { get; private set; } = "root";
    public string Password { get; private set; } = "root";

    public void Load(ConfigFile file)
    {
        Server = file.GetValue(SectionName, "Server", Server).AsString();
        Name = file.GetValue(SectionName, "DB_Name", Name).AsString();
        User = file.GetValue(SectionName, "User", User).AsString();
        Password = file.GetValue(SectionName, "Password", Password).AsString();

        string rawPort = file.GetValue(SectionName, "Port", Port.ToString()).AsString();
        Port = uint.TryParse(rawPort, out uint p) ? p : Port;
    }

    public void Save(ConfigFile file)
    {
        file.SetValue(SectionName, "Server", Server);
        file.SetValue(SectionName, "Port", Port.ToString());
        file.SetValue(SectionName, "DB_Name", Name);
        file.SetValue(SectionName, "User", User);
        file.SetValue(SectionName, "Password", Password);
    }

    public string ToConnectionString() => new MySqlConnectionStringBuilder
    {
        Server = Server,
        Port = Port,
        Database = Name,
        UserID = User,
        Password = Password,
        ConnectionTimeout = 5
    }.ConnectionString;
}