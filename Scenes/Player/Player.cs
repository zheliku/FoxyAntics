using Godot;
using System;

public partial class Player : CharacterBody2D
{
	private enum PlayerState
	{
		IDLE,
		RUN,
		JUMP,
		FALL,
		HURT
	}

	[Export(PropertyHint.Range, "0,1000,1")]
	public float Gravity = 690.0f;

	[Export(PropertyHint.Range, "0,1000,1")]
	public float Speed = 120.0f;

	[Export(PropertyHint.Range, "-1000,0,1")]
	public float JumpVelocity = -270.0f;

	[Export(PropertyHint.Range, "0,1000,1")]
	public float MaxFallVelocity = 300.0f;

	[Export] private Sprite2D _sprite2D;
	[Export] private AudioStreamPlayer2D _sound;

	[Export] private Label _label;
	[Export] private AudioStreamPlayer2D _jumpSound;

	private PlayerState _state = PlayerState.IDLE;

	public bool IsStill => Mathf.IsZeroApprox(Velocity.X);
	public bool IsFalling => Velocity.Y > 0.0f;
	public bool OnFloor => IsOnFloor();

	public override void _EnterTree()
	{
		AddToGroup(GameConstants.GROUP_PLAYER);
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		velocity.X = 0;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity.Y += Gravity * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
			_jumpSound.Play();
		}

		if (Input.IsActionPressed("left"))
		{
			velocity.X = -Speed;
			_sprite2D.FlipH = true;
		}

		if (Input.IsActionPressed("right"))
		{
			velocity.X = Speed;
			_sprite2D.FlipH = false;
		}

		velocity.Y = Mathf.Clamp(velocity.Y, JumpVelocity, MaxFallVelocity);

		Velocity = velocity;
		MoveAndSlide();

		_label.Text = $"Velocity: {Velocity}\nState: {_state}";
	}
}
