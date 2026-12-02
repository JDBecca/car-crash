using Godot;

namespace CarCrash;

public partial class GoArrow : Control
{

	private Tween _blinkTween;
	private AnimatedSprite2D _currentSprite;
	private const float LateralArrowMargin = 136.0f;
	private const int _arrowSpriteMargin = 2;
	private const float TopArrowMargin = 24.0f;

	public override void _Ready()
	{
		Visible = false;
		_currentSprite = GetNode<AnimatedSprite2D>("GoArrowSprite");
	}

	public void ShowArrow(CameraManager.SectionDirection dir)
	{
		var texture = _currentSprite.SpriteFrames.GetFrameTexture(_currentSprite.Animation, _currentSprite.Frame); 
		int arrowWidth = texture.GetWidth() + _arrowSpriteMargin;
		int arrowHeight = texture.GetHeight();
		Visible = true;
		_currentSprite.Play();

		switch (dir)
		{
			case CameraManager.SectionDirection.Right:
				RotationDegrees = 0;
				Position = new Vector2(GameLogic.ScreenWidth - arrowWidth, LateralArrowMargin - arrowHeight);
				break;
			case CameraManager.SectionDirection.Left:
				RotationDegrees = 180;
				Position = new Vector2(arrowWidth, LateralArrowMargin);
				break;
			case CameraManager.SectionDirection.Down:
				RotationDegrees = 90;
				Position = new Vector2(GameLogic.ScreenCenterX + (arrowHeight / 2), GameLogic.ScreenHeight - arrowWidth);
				break;
			case CameraManager.SectionDirection.Up:
				RotationDegrees = 270;
				Position = new Vector2(GameLogic.ScreenCenterX - (arrowHeight / 2), TopArrowMargin + arrowWidth);
				break;
		}

		StartBlinking();
	}

	public void HideArrow()
	{
		Visible = false;
		_blinkTween?.Kill();
	}

	private void StartBlinking()
	{
		_blinkTween?.Kill();
		_blinkTween = CreateTween().SetLoops();
		_blinkTween.TweenProperty(this, "modulate:a", 0.1f, 0.50f);
		_blinkTween.TweenProperty(this, "modulate:a", 1.0f, 0.50f);
	}
}
