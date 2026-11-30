using Godot;

namespace CarCrash;

public interface IConfigSection
{
    string SectionName { get; }
    void Load(ConfigFile file);
    void Save(ConfigFile file);
}