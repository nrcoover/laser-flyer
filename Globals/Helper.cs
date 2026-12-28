using Godot;

public partial class Helper : Node
{
  public static Helper Instance { get; private set; }

  public override void _Ready()
  {
    Instance ??= this;
  }

  public void PauseGame()
  {
    GetTree().Paused = true;
  }

  public void UnpauseGame()
  {
    GetTree().Paused = false;
  }
}
