using Godot;
using LaserFlyer.Constants;

public partial class GameUi : Control
{
  [Export] private Label _gameOverLabel;

  private Plane plane;

  public override void _UnhandledInput(InputEvent @event)
  {
    // if (@event.IsActionPressed("testkey"))
    // {
    //   GD.Print("TODO: Please setup this key!");
    // }
  }

  public override void _Ready()
  {
    GetPlayerPlaneReference();
    SubscribeToSignals();
  }

  private void SubscribeToSignals()
  {
    plane.PlaneDied += OnPlaneDied;
  }

  private void OnPlaneDied()
  {
    _gameOverLabel.Show();
  }


  private void GetPlayerPlaneReference()
  {
    plane = GetTree().GetFirstNodeInGroup(Constants.Groups.Scene.Plane) as Plane;

    if (plane == null)
    {
      GD.PrintErr("No Player Plane Found in scene!");
      QueueFree();
    }
  }
}
