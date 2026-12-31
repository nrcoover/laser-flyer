using Godot;
using LaserFlyer.Constants;

public partial class GameUi : Control
{
  [Export] private Label _gameOverLabel;

  
	public override void _UnhandledInput(InputEvent @event)
  {
    if (@event.IsActionPressed(Constants.NativeActions.UiCancel))
    {
      GameManager.LoadMainMenu();
    }
  }

  public override void _Ready()
  {
    SubscribeToSignals();
  }

  public override void _ExitTree()
  {
    UnsubscribeFromSignals();
  }

  private void SubscribeToSignals()
  {
    SignalManager.Instance.PlaneDied += OnPlaneDied;
  }

  private void UnsubscribeFromSignals()
  {
    SignalManager.Instance.PlaneDied -= OnPlaneDied;
  }

  private void OnPlaneDied()
  {
    _gameOverLabel.Show();
  }
}
