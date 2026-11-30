using Godot;

namespace CarCrash;

public partial class PlayerCar : CarTemplate
{

	public bool IsInputEnabled { get; set; } = true;

	public override void _Ready()
	{
		base._Ready();
		AddToGroup("Players");
		AddToGroup("Cars");
	}

	protected override void CarInputs(double delta)
	{
		if (!IsInputEnabled)
		{
			_steerInput = 0.0f;
			_throttleInput = 0.0f;
			return;
		}
		base.CarInputs(delta);
	}

	protected override void OnCarCrashed(IDamageable target, float damageDealt, float hitZoneMultiplier)
	{
		if (target.IsInGroup("Enemies"))
		{
			bool isRearHit = damageDealt > 0 && hitZoneMultiplier >= _backBumperHitMultiplier;
			ScoreManager.ApplyPoints.SetRamScore(isRearHit);
		}
	}

	public void ResetForNewSection(Vector2 offset)
	{
		GlobalPosition += offset;
		Velocity = Vector2.Zero;
		PreCollisionVelocity = Vector2.Zero;
	}
}