using Godot;

namespace CarCrash;

public class KeyboardCarInput : ICarInputProvider
{
    private readonly string _right;
    private readonly string _left;
    private readonly string _forward;
    private readonly string _backward;

    public KeyboardCarInput(string rightAction, string leftAction, string forwardAction, string backwardAction)
    {
        _right = rightAction;
        _left = leftAction;
        _forward = forwardAction;
        _backward = backwardAction;
    }

    public void Update(double delta) { }
    public float GetSteering() => Input.GetActionStrength(_right) - Input.GetActionStrength(_left);
    public float GetThrottle() => Input.GetActionStrength(_forward) - Input.GetActionStrength(_backward);
}