using Godot;

namespace CarCrash;

public partial class ScoreManager : Node
{
	[Signal] public delegate void ScoreChangedEventHandler(int newScore);

	[Export] public ScoreConfig Config { get; set; }
	public static ScoreManager Instance { get; private set; }
	public static ScoreApplyPoints ApplyPoints { get; private set; }
	public int Score { get; private set; } = 0;

	public override void _Ready()
	{
		Instance = this;
		Config ??= new ScoreConfig();
		ApplyPoints = new ScoreApplyPoints(this, Config);
	}

	public void AddScore(int points)
	{
		Score += points;
		EmitSignal(SignalName.ScoreChanged, Score);
	}

	public void ResetScore()
	{
		Score = 0;
		EmitSignal(SignalName.ScoreChanged, Score);
	}
}
