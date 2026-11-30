using Godot;

namespace CarCrash;

public partial class MainMenu : Control
{
	private void OnStartButtonPressed() => GetTree().ChangeSceneToFile("res://Scenes/Game.tscn");

	private void OnQuitButtonPressed() => GetTree().Quit();

	private void OnBackButtonPressed() => GetTree().ChangeSceneToFile("res://Scenes/MainMenu.tscn");

	private void OnScoreboardButtonPressed() => GetTree().ChangeSceneToFile("res://Scenes/Scoreboard.tscn");
}
