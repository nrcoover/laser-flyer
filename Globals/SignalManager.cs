using Godot;

public partial class SignalManager : Node
{
  public static SignalManager Instance { get; private set; }
  
	[Signal] public delegate void PlaneDiedEventHandler();

  public override void _Ready()
  {
    Instance ??= this;
  }

  public static void EmitPlaneDied()
  {
    Instance.EmitSignal(SignalName.PlaneDied);
  }

}
