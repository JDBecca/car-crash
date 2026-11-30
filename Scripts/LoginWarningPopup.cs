using Godot;

namespace CarCrash;

public partial class LoginWarningPopup : CanvasLayer
{
    [Signal] public delegate void RegisterRequestedEventHandler();
    [Signal] public delegate void CancelRequestedEventHandler();

    private LoginWarningLabel _labels;
    private LoginWarningButtons _buttons;
    public override void _Ready()
    {
        _labels = GetNode<LoginWarningLabel>("%LabelsContainer");
        _buttons = GetNode<LoginWarningButtons>("%ButtonsContainer");

        _buttons.RegisterUser += () => EmitSignal(SignalName.RegisterRequested);
        _buttons.Cancel += () => EmitSignal(SignalName.CancelRequested);
    }
    public void Display(bool userExist) => _labels.SetMessage(userExist);

    public void SetBusy(bool isBusy) => _buttons.SetBusy(isBusy);

    public void Close() => QueueFree();
}