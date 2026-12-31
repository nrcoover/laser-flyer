using Godot;
using LaserFlyer.Constants;

public partial class Plane : CharacterBody2D
{
	const float JUMP_POWER = -350.0f;

	[ExportGroup("Components")]
	[Export] private AnimationPlayer _animator;
	[Export] private AudioStreamPlayer2D _engineSound;

	float _gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle(); // returns float from Variant

	bool _jumped = false;

  public override void _EnterTree()
  {
    AddToGroup(Constants.Groups.Scene.Plane);
  }

	public override void _Ready()
	{
	}

	public override void _PhysicsProcess(double delta)
	{
		ApplyGravity(delta);
		MoveAndSlide();
		ProcessFloorCheck();
	}

  public override void _UnhandledInput(InputEvent @event)
  {
    if (@event.IsActionPressed(Constants.Actions.Jump))
		{
			_jumped = true;
		}
  }

	public void Die()
	{
		_engineSound.Stop();
		SignalManager.EmitPlaneDied();
    Helper.Instance.PauseGame();
	}

	private float CalculateGravity(double delta)
	{
		// MoveAndSlide() applies delta to the velocity vector, however
		// it does not apply delta to accelerations, like Gravity
		return _gravity * (float)delta; 
	}

	private void ApplyGravity(double delta)
	{
		var velocity = Velocity;

		velocity.Y += CalculateGravity(delta);

		velocity = HandleJumping(velocity);

		Velocity = velocity;
	}

	private Vector2 HandleJumping(Vector2 currentVelocity)
	{
		if (_jumped == false)
		{
			return currentVelocity;
		}

		_jumped = false;

		var velocity = currentVelocity;

		velocity.Y = JUMP_POWER;

		PlayJumpAnimation();

		return velocity;
	}

	private void ProcessFloorCheck()
	{
		if (IsOnFloor())
		{
			Die();
		}
	}

	private void PlayJumpAnimation()
	{
		_animator.Play(Constants.Animations.Plane.Rotate);
	}
}
