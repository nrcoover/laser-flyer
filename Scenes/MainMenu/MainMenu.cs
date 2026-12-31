using Godot;
using LaserFlyer.Constants;

public partial class MainMenu : Control
{
  public override void _Ready()
  {
    Helper.Instance.UnpauseGame();
  }

  public override void _UnhandledInput(InputEvent @event)
  {
    if (@event.IsActionPressed(Constants.NativeActions.UiCancel)
      || @event.IsActionPressed(Constants.Actions.Jump))
    {
      GameManager.LoadGame();
    }
  }
}
