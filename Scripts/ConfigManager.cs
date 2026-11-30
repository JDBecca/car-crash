using System.Collections.Generic;
using System.IO;
using Godot;

namespace CarCrash;

public partial class ConfigManager : Node
{

    public static ConfigManager Instance { get; private set; }
    public DatabaseSettings Database { get; private set; } = new();

    private readonly List<IConfigSection> _sections = new();
    private string _iniPath;

    public override void _Ready()
    {
        Instance = this;
        _sections.Add(Database);

        _iniPath = ResolvePath();
        LoadConfig();
    }

    private static string ResolvePath()
    {
        string folder = OS.HasFeature("editor") ? ProjectSettings.GlobalizePath("res://") : OS.GetExecutablePath().GetBaseDir();

        return Path.Combine(folder, "config.ini");
    }

    private void LoadConfig()
    {
        if (!File.Exists(_iniPath))
        {
            GD.Print("config.ini DOESNT EXISTS. Creating one with default values...");
            SaveConfig();
            return;
        }

        var config = new ConfigFile();
        Error err = config.Load(_iniPath);

        if (err != Error.Ok)
        {
            GD.PrintErr($"ERRROR reading config file. {err}");
            return;
        }

        foreach (IConfigSection section in _sections) { section.Load(config); }
    }

    private void SaveConfig()
    {
        var config = new ConfigFile();

        foreach (IConfigSection section in _sections) { section.Save(config); }

        Error err = config.Save(_iniPath);
        if (err != Error.Ok)
        {
            GD.PrintErr($"ERRROR creating config file. {err}");
        }
    }
}