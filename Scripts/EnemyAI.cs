using System;
using Godot;

namespace CarCrash;

public partial class EnemyAI : CarTemplate
{
	public override void _Ready()
	{
		base._Ready();
		AddToGroup("Enemies");
		AddToGroup("Cars");
	}
	protected override void OnCarCrashed(IDamageable target, float damageDealt, float hitZoneMultiplier)
	{
		if (inputProvider is AiCarInput ai)
		{
			ai.HandleCarCrashed(target, damageDealt, hitZoneMultiplier);
		}
	}
}
