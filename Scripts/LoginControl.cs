using Godot;
using System;
using System.Threading.Tasks;

namespace CarCrash;

public partial class LoginControl : Node
{
	[Export] private GameOverButtons _buttonsView = null!;

	private const string _mainMenuScene = "res://Scenes/MainMenu.tscn";
	private const string _scoreboardScene = "res://Scenes/Scoreboard.tscn";
	private const string _warningScene = "res://Scenes/LoginWarning.tscn";

	private AuthService _authService;

	public override void _Ready()
	{
		_authService = AppServices.Auth;
		_buttonsView.LoginRequest += OnLoginRequest;
		_buttonsView.ExitRequest += OnExitRequest;
	}

	private void OnExitRequest()
	{
		ScoreManager.Instance.ResetScore();
		GetTree().ChangeSceneToFile(_mainMenuScene);
	}

	private async void OnLoginRequest(string username, string password)
	{
		_buttonsView.SetLoading(true);
		int currentScore = ScoreManager.Instance.Score;

		AuthResult result = await _authService.LoginAsync(username, password, currentScore);

		switch (result)
		{
			case AuthResult.Ok:
				OnLoginComplete();
				break;
			case AuthResult.DatabaseError:
				_buttonsView.SetLoading(false);
				GD.PrintErr("ERROR querying database");
				break;
			case AuthResult.InvalidCredentials or AuthResult.UserNotFound:
				ShowWarning(username, password, currentScore, userExist: result == AuthResult.InvalidCredentials);
				break;
		}
	}

	private void ShowWarning(string username, string password, int currentScore, bool userExist)
	{
		var popup = GD.Load<PackedScene>(_warningScene).Instantiate<LoginWarningPopup>();
		GetTree().CurrentScene.AddChild(popup);
		popup.Display(userExist);

		popup.RegisterRequested += async () =>
		{
			popup.SetBusy(true);
			AuthResult result = await _authService.RegisterAndLoginAsync(username, password, currentScore);

			if (!IsInstanceValid(popup)) { return; }

			if (result == AuthResult.Ok)
			{
				popup.Close();
				OnLoginComplete();
				return;
			}
			popup.SetBusy(false);
			GD.PrintErr("Error registering user");
		};
		popup.CancelRequested += () =>
		{
			_buttonsView.SetLoading(false);
			popup.Close();
		};
	}

	private void OnLoginComplete()
	{
		ScoreManager.Instance.ResetScore();
		GetTree().ChangeSceneToFile(_scoreboardScene);
	}
}
