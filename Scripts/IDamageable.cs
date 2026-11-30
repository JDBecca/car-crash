using Godot;

namespace CarCrash;

public interface IDamageable
{
	int CurrentHealth { get; }
	int MaxHealth { get; }
	bool IsInGroup(StringName groupName);
	void TakeDamage(int damage, Vector2 impactForce, Node2D attacker);
}
