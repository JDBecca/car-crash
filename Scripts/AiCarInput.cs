using System;
using Godot;

namespace CarCrash;

public class AiCarInput : ICarInputProvider
{
    private readonly CarTemplate _car;

    private float _steerInput;
    private float _throttleInput;

    public enum AIState
    {
        SeekAndRam,
        SeekForHeal,
        TakeDistance,
        Unstuck
    }

    private enum StuckType
    {
        FrontStuck,
        LoopStuck
    }

    private float _desiredMaxRetreatDistance = 60.0f;
    private float _desiredRetreatDistance = 60.0f;
    private float _retargetInterval = 1.0f;
    private float _stuckCheckInterval = 0.5f;

    public AIState CurrentState { get; private set; } = AIState.SeekAndRam;
    private StuckType UnstuckType = StuckType.FrontStuck;

    private float _trackingAccuracy = 3.5f;
    private float _steeringReactionSpeed = 4.0f;
    private Vector2 _aimPosition = Vector2.Zero;

    private Node2D _currentTarget;
    private float _retargetTimer = 0.0f;
    private float _stateTimer = 0.0f;
    private float _stuckTimer = 0.0f;
    private float _pursuitTimer = 0.0f;
    [Export] private int _minHealthForHeal = 60;
    private int _retreatDirection = -1;
    private Vector2 _retreatPoint = Vector2.Zero;


    public AiCarInput(CarTemplate car) => _car = car;

    public void Update(double delta)
    {
        float fdelta = (float)delta;
        _retargetTimer += fdelta;
        _stateTimer += fdelta;

        CheckStuck(fdelta);
        CheckHealth();

        if (_retargetTimer >= _retargetInterval)
        {
            _retargetTimer = 0.0f;
            if (_car.CurrentHealth > _minHealthForHeal || _car.GetTree().GetNodeCountInGroup("Heal") <= 0)
            {
                SwitchState(AIState.SeekAndRam);
                SetNewTarget(null);
            }
            else
            {
                SwitchState(AIState.SeekForHeal);
                SetNewPickupTarget();
            }
        }

        switch (CurrentState)
        {
            case AIState.SeekAndRam:
                RammingState(fdelta);
                break;
            case AIState.SeekForHeal:
                HealingState(fdelta);
                break;
            case AIState.TakeDistance:
                TakeDistanceState();
                break;
            case AIState.Unstuck:
                UnstuckState();
                break;
        }
    }

    private void SteerToward(Vector2 worldPoint, float fdelta)
    {
        if (_aimPosition == Vector2.Zero) { _aimPosition = worldPoint; }

        _aimPosition = _aimPosition.Lerp(worldPoint, _trackingAccuracy * fdelta);

        Vector2 toAimedPoint = _aimPosition - _car.GlobalPosition;
        float desiredSteer = 0.0f;
        if (toAimedPoint.LengthSquared() > 0.001f)
        {
            float cross = _car.Transform.X.Cross(toAimedPoint.Normalized());
            desiredSteer = Mathf.Clamp(cross * 2.5f, -1.0f, 1.0f);
        }
        _steerInput = Mathf.MoveToward(_steerInput, desiredSteer, _steeringReactionSpeed * fdelta);
        _throttleInput = 1.0f;
    }

    private void RammingState(float fdelta)
    {
        if (!GodotObject.IsInstanceValid(_currentTarget))
        {
            SetNewTarget(null);
            if (!GodotObject.IsInstanceValid(_currentTarget))
            {
                _throttleInput = 0.0f;
                _steerInput = Mathf.MoveToward(_steerInput, 0.0f, _steeringReactionSpeed * fdelta);
                return;
            }
        }

        _pursuitTimer += fdelta;
        SteerToward(_currentTarget.GlobalPosition, fdelta);
    }

    private void HealingState(float fdelta)
    {
        if (!GodotObject.IsInstanceValid(_currentTarget) || _car.CurrentHealth > _minHealthForHeal)
        {
            SetNewPickupTarget();
            if (!GodotObject.IsInstanceValid(_currentTarget) || _car.CurrentHealth > _minHealthForHeal)
            {
                SwitchState(AIState.SeekAndRam);
                return;
            }
        }

        SteerToward(_currentTarget.GlobalPosition, fdelta);
    }

    private void TakeDistanceState()
    {
        if (!GodotObject.IsInstanceValid(_currentTarget))
        {
            if (_car.CurrentHealth <= _minHealthForHeal)
            {
                SwitchState(AIState.SeekForHeal);
            }
            else
            {
                SwitchState(AIState.SeekAndRam);
            }
            return;
        }

        float distanceToTarget = _car.GlobalPosition.DistanceTo(_currentTarget.GlobalPosition);

        Vector2 forward = _car.Transform.X;
        float cross = forward.Cross(_retreatPoint);
        _steerInput = Mathf.Clamp(cross * 2.5f, -1.0f, 1.0f);

        _throttleInput = 1.0f;

        if (distanceToTarget >= _desiredRetreatDistance)
        {
            SwitchState(AIState.SeekAndRam);
        }
    }

    private void UnstuckState()
    {
        if (UnstuckType == StuckType.FrontStuck)
        {
            _throttleInput = -1.0f;
            _steerInput = 1.0f;
        }
        else if (UnstuckType == StuckType.LoopStuck)
        {
            _retreatDirection = 1;
            _desiredRetreatDistance = 35.0f;
            SwitchState(AIState.TakeDistance);
        }
        if (_stateTimer >= 1.0f)
        {
            SwitchState(AIState.SeekAndRam);
        }
    }

    private void CheckStuck(float fdelta)
    {
        if (CurrentState == AIState.Unstuck) { return; }

        if (Mathf.Abs(_throttleInput) > 0.5f && _car.Velocity.Length() < 25.0f)
        {
            _stuckTimer += fdelta;
            if (_stuckTimer >= _stuckCheckInterval)
            {
                _stuckTimer = 0.0f;
                UnstuckType = StuckType.FrontStuck;
                SwitchState(AIState.Unstuck);
            }
        }
        else if (CurrentState == AIState.SeekAndRam && _pursuitTimer >= 8.0f)
        {
            _retargetTimer = -2.0f;
            _pursuitTimer = 0.0f;
            if (_car.GetTree().GetNodeCountInGroup("Cars") > 2)
            {
                SetNewTarget(_currentTarget);
            }
            else
            {
                UnstuckType = StuckType.LoopStuck;
                SwitchState(AIState.Unstuck);
            }
        }
        else
        {
            _stuckTimer = Mathf.Max(0.0f, _stuckTimer - fdelta);
        }
    }

    private void CheckHealth()
    {
        if (_car.CurrentHealth <= _minHealthForHeal && _car.GetTree().GetNodeCountInGroup("Heal") > 0)
        {
            if (CurrentState != AIState.SeekForHeal) { SwitchState(AIState.SeekForHeal); }
        }
    }

    private void SwitchState(AIState state)
    {
        CurrentState = state;
        _stateTimer = 0.0f;

        if (state == AIState.TakeDistance && GodotObject.IsInstanceValid(_currentTarget))
        {
            Vector2 away = (_car.GlobalPosition - _currentTarget.GlobalPosition).Normalized();
            float randomAngle = (float)GD.RandRange(-Mathf.Pi / 3.0f, Mathf.Pi / 3.0f);
            if (_retreatDirection > 0) { randomAngle = Math.Abs(randomAngle); }
            _retreatPoint = away.Rotated(randomAngle);
        }
    }

    public void HandleCarCrashed(IDamageable target, float damageDealt, float hitZoneMultiplier)
    {
        _pursuitTimer = 0.0f;
        _retreatDirection = -1;
        _desiredRetreatDistance = _desiredMaxRetreatDistance;
        SwitchState(AIState.TakeDistance);
    }
    private void SetNewTarget(Node2D ignoredTarget)
    {
        _currentTarget = FindNearestInGroup("Cars", candidate =>
        {
            if (candidate == _car || candidate == ignoredTarget) return false;
            if (candidate is CarTemplate car && car.CurrentHealth <= 0) return false;
            return true;
        });
        if (_currentTarget != null) { _aimPosition = _currentTarget.GlobalPosition; }
    }


    private void SetNewPickupTarget()
    {
        if (_car.CurrentHealth > _minHealthForHeal)
        {
            _currentTarget = null;
            return;
        }

        _currentTarget = FindNearestInGroup("Heal");

        if (_currentTarget != null) { _aimPosition = _currentTarget.GlobalPosition; }
    }

    private Node2D FindNearestInGroup(string groupName, Func<Node2D, bool> filter = null)
    {
        var nodes = _car.GetTree().GetNodesInGroup(groupName);
        Node2D bestTarget = null;
        float shortestDist = float.MaxValue;

        foreach (Node node in nodes)
        {
            if (node is Node2D candidate && GodotObject.IsInstanceValid(candidate) && !candidate.IsQueuedForDeletion())
            {
                if (filter != null && !filter(candidate))
                {
                    continue;
                }

                float dist = _car.GlobalPosition.DistanceSquaredTo(candidate.GlobalPosition);
                if (dist < shortestDist)
                {
                    shortestDist = dist;
                    bestTarget = candidate;
                }
            }
        }

        return bestTarget;
    }
    public float GetSteering() => _steerInput;
    public float GetThrottle() => _throttleInput;
}