using Godot;
using LaserFlyer.Constants;

public partial class Game : Node2D
{
	[ExportGroup("Packed Scenes")]
	[Export] private PackedScene _pipesScene;


	[ExportGroup("Components")]
	[Export] private Timer _spawnTimer;
	[Export] private Marker2D _upperSpawnPoint;
	[Export] private Marker2D _lowerSpawnPoint;
	[Export] private Node _pipesContainer;


	public override void _Ready()
	{
		SubscribeToSignals();
		SpawnPipes();
	}

	public override void _UnhandledInput(InputEvent @event)
  {
    if (@event.IsActionPressed(Constants.NativeActions.UiCancel))
    {
      GameManager.LoadMainMenu();
    }
  }



#region Signals

	private void SubscribeToSignals()
	{
		_spawnTimer.Timeout += OnSpawnTimerTimeout;
	}

	private void OnSpawnTimerTimeout()
	{
		SpawnPipes();
	}

#endregion



#region Utilities

	private Vector2 GetRandomSpawnPoint()
	{
		float spawnYValue = (float)GD.RandRange(
			_upperSpawnPoint.Position.Y,
			_lowerSpawnPoint.Position.Y
		);

		var spawnPoint = new Vector2(
			_upperSpawnPoint.Position.X,
			spawnYValue
		);

		return spawnPoint;
	}

	private void SpawnPipes()
	{
		Pipes newPipe = _pipesScene.Instantiate<Pipes>();
		newPipe.Position = GetRandomSpawnPoint();
		_pipesContainer.AddChild(newPipe);
	}

#endregion
}
