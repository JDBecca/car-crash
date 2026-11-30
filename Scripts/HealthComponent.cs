using Godot;
using System;

namespace CarCrash;

public partial class HealthComponent : Node
{
	[Signal] public delegate void DiedEventHandler(CarTemplate killer);
	[Signal] public delegate void HealthChangedEventHandler(int CurrentHealth);

	[Export] public int MaxHealth { get; private set; } = 100;
	public int CurrentHealth { get; private set; }

	public bool IsDead => CurrentHealth <= 0;

	public override void _Ready() => CurrentHealth = MaxHealth;

	public void TakeDamage(int damage, Node2D attacker = null)
	{
		if (IsDead || damage <= 0) { return; }

		CurrentHealth = Math.Max(0, CurrentHealth - damage);
		EmitSignal(SignalName.HealthChanged, CurrentHealth);

		if (IsDead) { EmitSignal(SignalName.Died, attacker); }
	}

	public void Heal(int amount)
	{
		if (IsDead || amount <= 0) { return; }

		CurrentHealth = Math.Min(CurrentHealth + amount, MaxHealth);
		EmitSignal(SignalName.HealthChanged, CurrentHealth);
	}
}
