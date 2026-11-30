using Godot;
using MySqlConnector;

namespace CarCrash;

public partial class AppServices : Node
{
    public static AuthService Auth { get; private set; }
    public static IScoreRepository Scores { get; private set; }
    private MySqlDataSource _dataSource;

    public override void _Ready()
    {
        DatabaseSettings db = ConfigManager.Instance.Database;
        _dataSource = new MySqlDataSource(db.ToConnectionString());

        var mysql = new MySqlManager(_dataSource);
        Auth = new AuthService(mysql, mysql);
        Scores = mysql;
    }

    public override void _ExitTree()
    {
        _dataSource?.Dispose();
        base._ExitTree();
    }
}