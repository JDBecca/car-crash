using Godot;
using System;

namespace CarCrash;

public static class CollisionDamageCalculator
{
    public struct CrashInput
    {
        public Vector2 MyVelocity;
        public Vector2 OtherCarVelocity;
        public Vector2 CollisionNormal;
        public float MaxSpeed;
        public int MaxCrashDamage;
        public float RecoilMultiplier;
        public float MyHitZoneMultiplier;
        public float OtherCarHitMultiplier;
        public float MyKnockBackFactor;
        public float OtherCarKnockbackFactor;
    }

    public struct CrashResult
    {
        public int MyDamage;
        public int OtherCarDamage;
        public Vector2 MyImpulse;
        public Vector2 OtherCarImpulse;
        public bool IsValidCollision;
    }

    public static CrashResult Calculate(CrashInput input, float minSpeedToDamage)
    {
        Vector2 relativeVelocity = input.MyVelocity - input.OtherCarVelocity;
        float crashSpeed = relativeVelocity.Length();
        if (crashSpeed < minSpeedToDamage) { return new CrashResult { IsValidCollision = false }; }

        Vector2 dirTowardsOtherCar = -input.CollisionNormal;

        float myCarVelocity = input.MyVelocity.Dot(dirTowardsOtherCar);
        float otherCarVelocity = input.OtherCarVelocity.Dot(dirTowardsOtherCar);

        float closingSpeed = myCarVelocity - otherCarVelocity;

        float impulseMagnitude = 0f;
        if (closingSpeed > 0)
        {
            float restitution = 0.2f;
            impulseMagnitude = closingSpeed * (1.0f + restitution) * 0.5f;
        }

        Vector2 impulseVector = dirTowardsOtherCar * impulseMagnitude;
        Vector2 otherCarImpulse = impulseVector * input.OtherCarKnockbackFactor;
        Vector2 myImpulse = impulseVector * input.MyKnockBackFactor;

        float myPush = Mathf.Max(0.0f, input.MyVelocity.Dot(dirTowardsOtherCar));
        float otherCarPush = Mathf.Max(0.0f, input.OtherCarVelocity.Dot(input.CollisionNormal));
        float totalPush = myPush + otherCarPush;

        if (totalPush <= 1.0f) { return new CrashResult { IsValidCollision = false }; ; }

        float myPushShare = myPush / totalPush;
        float otherCarPushShare = otherCarPush / totalPush;

        float baseDamage = Mathf.Clamp(crashSpeed / input.MaxSpeed, 0f, 1f) * input.MaxCrashDamage;
        float damageToOtherCar;
        float selfDamage;

        if (otherCarPushShare <= 0.3f)
        {
            damageToOtherCar = baseDamage * input.OtherCarHitMultiplier;
            selfDamage = baseDamage * input.MyHitZoneMultiplier * input.RecoilMultiplier;

        }
        else if (myPushShare <= 0.3f)
        {
            selfDamage = baseDamage * input.MyHitZoneMultiplier;
            damageToOtherCar = baseDamage * input.RecoilMultiplier * input.OtherCarHitMultiplier;

        }
        else
        {
            selfDamage = baseDamage * otherCarPushShare * input.MyHitZoneMultiplier;
            damageToOtherCar = baseDamage * myPushShare * input.OtherCarHitMultiplier;
        }

        return new CrashResult
        {
            IsValidCollision = true,
            MyDamage = Math.Clamp((int)Math.Floor(selfDamage), 0, input.MaxCrashDamage),
            OtherCarDamage = Math.Clamp((int)Math.Ceiling(damageToOtherCar), 0, input.MaxCrashDamage),
            MyImpulse = myImpulse,
            OtherCarImpulse = otherCarImpulse,
        };
    }
}