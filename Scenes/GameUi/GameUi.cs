using System;
using Godot;
using LaserFlyer.Constants;

public partial class GameUi : Control
{
  [ExportGroup("Components")]
  [Export] private Label _gameOverLabel;
  [Export] private Label _PressSpaceLabel;
  [Export] private Label _scoreLabel;
  [Export] private Timer _gameOverWaitTimer;
  [Export] private AudioStreamPlayer _gameOverSound;
  
  private int _score = 0;
  
	public override void _UnhandledInput(InputEvent @event)
  {
    if (@event.IsActionPressed(Constants.NativeActions.UiCancel))
    {
      GameManager.LoadMainMenu();
    }

    if (_PressSpaceLabel.Visible && @event.IsActionPressed(Constants.Actions.Jump))
    {
      GameManager.LoadMainMenu();
    }
  }

  public override void _Ready()
  {
    SubscribeToSignals();

    UpdateScoreLabel();
  }

  public override void _ExitTree()
  {
    UnsubscribeFromSignals();
  }

  private void SubscribeToSignals()
  {
    // Alternative way of handling global signal connections
    // Handles subscribing and unsubscribing, so ExitTree disconnect is unnecessary.
    // SignalManager.Instance.Connect(
    //   SignalManager.SignalName.PlaneDied,
    //   Callable.From(OnPlaneDied)
    // );

    SignalManager.Instance.PlaneDied += OnPlaneDied;
    SignalManager.Instance.PointScored += OnPointScored;
    _gameOverWaitTimer.Timeout += OnGameOverWaitTimerTimeout;
  }

  private void UnsubscribeFromSignals()
  {
    SignalManager.Instance.PlaneDied -= OnPlaneDied;
    SignalManager.Instance.PointScored -= OnPointScored;
  }

  private void OnPlaneDied()
  {
    _gameOverLabel.Show();
    _gameOverWaitTimer.Start();
    _gameOverSound.Play();
  }

  private void OnPointScored()
  {
    _score += 1;
    UpdateScoreLabel();
    SaveDataManager.Instance.HighScore = _score;
  }

  private void OnGameOverWaitTimerTimeout()
  {
    _gameOverLabel.Hide();
    _PressSpaceLabel.Show();
  }

  private void UpdateScoreLabel()
  {
    _scoreLabel.Text = _score.ToString("D3");
  }
}
