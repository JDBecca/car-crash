using System.Dynamic;
using Godot;

namespace CarCrash;

public partial class GameOverUI : Control
{

	public bool GameOverWin { get; private set; }
	public int WinnerPlayerID { get; private set; }

	public void Initialize(bool hasWon, int winnerID)
	{
		GameOverWin = hasWon;
		WinnerPlayerID = winnerID;
	}

	public override void _Ready()
	{
		Label gameOverLabel = GetNode<Label>("%GameOverStateLabel");
		if (GameOverWin)
		{
			gameOverLabel.Text = "YOU WIN!";
			gameOverLabel.ThemeTypeVariation = "Win";
			if (WinnerPlayerID != 0)
			{
				gameOverLabel.Text = "Player " + WinnerPlayerID + " WON";
			}
		}
		else
		{
			gameOverLabel.Text = "YOU LOSE";
			gameOverLabel.ThemeTypeVariation = "Lose";
		}

		GetNode<Label>("%ScorePointsLabel").Text = $"{ScoreManager.Instance.Score}";

	}
}
