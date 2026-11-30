using Godot;

namespace CarCrash;

public partial class LoginWarningButtons : VBoxContainer
{
    [Signal] public delegate void RegisterUserEventHandler();

    [Signal] public delegate void CancelEventHandler();

    private void OnNewUserButtonPressed() => EmitSignal(SignalName.RegisterUser);

    private void OnBackButtonPressed() => EmitSignal(SignalName.Cancel);

    public void SetBusy(bool isBusy) => GetNode<Button>("NewUserButton").Disabled = isBusy;
}
