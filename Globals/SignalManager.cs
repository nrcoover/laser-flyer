using Godot;

public partial class SignalManager : Node
{
  public static SignalManager Instance { get; private set; }
  
	[Signal] public delegate void PlaneDiedEventHandler();
  [Signal] public delegate void PointScoredEventHandler();

  public override void _Ready()
  {
    Instance ??= this;
  }

  public static void EmitPlaneDied()
  {
    Instance.EmitSignal(SignalName.PlaneDied);
  }

  public static void EmitPointScored()
  {
    Instance.EmitSignal(SignalName.PointScored);
  }
}
