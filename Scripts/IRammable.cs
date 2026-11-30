using Godot;

namespace CarCrash;

public interface IRammable : IDamageable
{
    Vector2 PreCollisionVelocity { get; }
    bool IsInHitCooldown { get; }
    float MinKnockbackMultiplier { get; }
    float MaxKnockbackMultiplier { get; }

    void ApplyRamImpact(int damage, Vector2 impactForce, Node2D attacker);
    float GetHitZoneMultiplier(Vector2 worldPosition);
}