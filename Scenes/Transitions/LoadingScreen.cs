using Godot;

public partial class LoadingScreen : Control
{
	public override async void _Ready()
	{
		await ToSignal(GetTree().CreateTimer(1.5), Timer.SignalName.Timeout);
		GameManager.LoadNextScene();
	}
}
