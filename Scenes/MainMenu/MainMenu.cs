using Godot;
using LaserFlyer.Constants;

public partial class MainMenu : Control
{
  [Export] private Label _highScoreLabel;

  public override void _Ready()
  {
    Helper.Instance.UnpauseGame();
    UpdateHighScoreLabel();
  }

  public override void _UnhandledInput(InputEvent @event)
  {
    if (@event.IsActionPressed(Constants.NativeActions.UiCancel)
      || @event.IsActionPressed(Constants.Actions.Jump))
    {
      GameManager.LoadGame();
    }
  }

  private void UpdateHighScoreLabel()
  {
    _highScoreLabel.Text = SaveDataManager.Instance.HighScore.ToString("D3");
  }
}
