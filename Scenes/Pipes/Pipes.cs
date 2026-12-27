using Godot;
using LaserFlyer.Constants;

public partial class Pipes : Node2D
{
	[ExportGroup("Custom Properties")]
	[Export] private float _speed = 120.0f;


	[ExportGroup("Components")]
	[Export] private VisibleOnScreenNotifier2D _visibleNotifier;
	[Export] private AnimationPlayer _laserAnimator;
	[Export] private Timer _lifeTimer;
	

	private bool _isSetForDestruction;


	public override void _Ready()
	{
		SubscribeToSignals();
		InitializeVariables();
		GD.Print($"Is Set for Destruction: {_laserAnimator.GetAnimation(Constants.Animations.Laser.Flash).LoopMode}");
	}

	public override void _PhysicsProcess(double delta)
	{
		HandleScrollMovement(delta);
		HandleSelfDestructCheck();
	}



#region Signals

	private void SubscribeToSignals()
	{
		_visibleNotifier.ScreenExited += OnScreenExited;
		_lifeTimer.Timeout += OnSelfDestructTimeout;
		_laserAnimator.AnimationFinished += OnLaserFlashAnimationFinished;
	}

	private void OnScreenExited()
	{
		_isSetForDestruction = true;
	}

	private void OnSelfDestructTimeout()
	{
		_isSetForDestruction = true;
	}

	private void OnLaserFlashAnimationFinished(StringName animationName)
	{
		if (animationName == Constants.Animations.Laser.Flash)
		{
			QueueFree();
		}
	}

#endregion



#region Handlers

	private void HandleScrollMovement(double delta)
	{
		var direction = Vector2.Left;
		Position += direction * _speed * (float)delta;
	}

	private void HandleSelfDestructCheck()
	{
		if (!_isSetForDestruction)
		{
			return;
		}

		if (_laserAnimator is null)
		{
			GD.PrintErr ("ERROR: No Laser Animator Found!");
			return;
		}

		Animation animation = _laserAnimator.GetAnimation(Constants.Animations.Laser.Flash);
		
		if (animation != null)
		{
			animation.LoopMode = Animation.LoopModeEnum.None;
		}

		SetAnimationLoopMode(Animation.LoopModeEnum.None);
	}

#endregion



#region Utilities

	private void InitializeVariables()
	{
		SetAnimationLoopMode(Animation.LoopModeEnum.Linear);
		_isSetForDestruction = false;
	}

	private void SetAnimationLoopMode(Animation.LoopModeEnum loopMode)
	{
		Animation animation = _laserAnimator.GetAnimation(Constants.Animations.Laser.Flash);
		
		if (animation != null)
		{
			animation.LoopMode = loopMode;
		}
	}

#endregion
}
