using Godot;

namespace CarCrash;

[GlobalClass]
public partial class ScoreConfig : Resource
{
    public int PickupPoints = 50;
    public int HitPoints = 100;
    public int CriticalHitPoints = 500;
    public int EnemyPoints = 1000;
    public int BossPoints = 3000;
    public int SectionClearedPoints = 5000;
    public int WinPoints = 10000;
}