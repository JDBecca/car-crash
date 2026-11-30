using Godot;

namespace CarCrash;

public partial class HealPickup : Node2D, IPickup
{
	[Export] private int _healingAmount = 50;

	public override void _Ready()
	{
		AddToGroup("Pickups");
		AddToGroup("Heal");
	}
	private void OnPickupBodyEntered(PhysicsBody2D body) => ApplyEffect(body);

	public void ApplyEffect(Node2D target)
	{
		if (target is IHealable healable)
		{
			if (healable.CurrentHealth >= healable.MaxHealth) { return; }

			healable.Heal(_healingAmount);

			if (target.IsInGroup("Players"))
			{
				ScoreManager.ApplyPoints.SetPickupScore();
			}
			QueueFree();
		}
	}
}
