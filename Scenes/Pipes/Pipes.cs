using Godot;
using LaserFlyer.Constants;

public partial class Pipes : Node2D
{
	[ExportGroup("Custom Properties")]
	[Export] private float _speed = 120.0f;


	[ExportGroup("Components")]
	[Export] private VisibleOnScreenNotifier2D _visibleNotifier;
	[Export] private Laser _laser;
	[Export] private AnimationPlayer _laserAnimator;
	[Export] private Timer _lifeTimer;
	[Export] private Area2D _upperPipe;
	[Export] private Area2D _lowerPipe;
	

	private Animation _uniqueFlashAnimation;
	private bool _isSetForDestruction;
	private bool _destructionCheckHandled;
	private string _uniqueAnimationName;


	public override void _Ready()
	{
		InitializeVariables();
		
		SubscribeToSignals();

		BeginUniqueAnimation();
	}

	public override void _PhysicsProcess(double delta)
	{
		HandleScrollMovement(delta);

		if (!_destructionCheckHandled)
		{
			HandleSelfDestructCheck();
		}
	}



#region Signals

	private void SubscribeToSignals()
	{
		_visibleNotifier.ScreenExited += OnScreenExited;
		_lifeTimer.Timeout += OnSelfDestructTimeout;
		_laserAnimator.AnimationFinished += OnLaserFlashAnimationFinished;
		_upperPipe.BodyEntered += OnPipeBodyEntered;
		_lowerPipe.BodyEntered += OnPipeBodyEntered;
		_laser.BodyExited += OnLaserBodyExited;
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
		if (animationName == _uniqueAnimationName)
		{
			_laserAnimator.GetAnimationLibrary("").RemoveAnimation(_uniqueAnimationName);

			QueueFree();
		}
	}

	private void OnPipeBodyEntered(Node2D body)
	{
		if (body is Plane)
		{
			(body as Plane).Die();
		}
	}

	private void OnLaserBodyExited(Node2D body)
	{
		if (body is Plane)
		{
			SignalManager.EmitPointScored();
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

		SetAnimationLoopMode(Animation.LoopModeEnum.None);
		_destructionCheckHandled = true;
	}

#endregion



#region Utilities

	private void InitializeVariables()
	{
		_isSetForDestruction = false;
		_destructionCheckHandled = false;
		_uniqueAnimationName = $"{Name}_{Constants.Animations.Laser.Flash}";
		CreateUniqueAnimationForInstance();
	}

	private void CreateUniqueAnimationForInstance()
	{
		Animation animation = _laserAnimator.GetAnimation(Constants.Animations.Laser.Flash);

		if (animation is null)
		{
			GD.PrintErr("Animation not found!");
			return;
		}

		_uniqueFlashAnimation = (Animation)animation.Duplicate();
		
		if (_uniqueFlashAnimation != null)
		{
			_laserAnimator.GetAnimationLibrary("").AddAnimation(_uniqueAnimationName, _uniqueFlashAnimation);
		}
	}

	private void SetAnimationLoopMode(Animation.LoopModeEnum loopMode)
	{
		_uniqueFlashAnimation.LoopMode = loopMode;
	}

	private void BeginUniqueAnimation()
	{
		_laserAnimator.Play(_uniqueAnimationName);
	}

#endregion
}
