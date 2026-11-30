using Godot;

namespace CarCrash;

public class ScoreApplyPoints
{
    private readonly ScoreManager _scoreManager;
    private readonly ScoreConfig _config;


    public ScoreApplyPoints(ScoreManager scoreManager, ScoreConfig config)
    {
        _scoreManager = scoreManager;
        _config = config;
    }
    public void SetPickupScore() => _scoreManager.AddScore(_config.PickupPoints);
    public void SetSectionScore() => _scoreManager.AddScore(_config.SectionClearedPoints);

    public void SetWinScore() => _scoreManager.AddScore(_config.WinPoints);

    public void SetRamScore(bool isRearHit)
    {
        int points = isRearHit ? _config.CriticalHitPoints : _config.HitPoints;
        _scoreManager.AddScore(points);
    }

    public void SetEliminationScore(CarTemplate enemy)
    {
        int points = enemy.IsInGroup("Boss") ? _config.BossPoints : _config.EnemyPoints;
        _scoreManager.AddScore(points);
    }
}