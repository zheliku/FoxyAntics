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
	public float RunSpeed = 120.0f;

	[Export(PropertyHint.Range, "-1000,0,1")]
	public float JumpVelocity = -270.0f;

	[Export(PropertyHint.Range, "0,1000,1")]
	public float MaxFallVelocity = 300.0f;

	[Export] public Vector2 HurtJumpVelocity = new(0, -130f);
	[Export] private Sprite2D _sprite;
	[Export] private Label _label;
	[Export] private AudioStreamPlayer2D _jumpSound;
	[Export] private AudioStreamPlayer2D _hurtSound;
	[Export] private Shooter _shooter;
	[Export] private Timer _hurtTimer;
	[Export] private Area2D _hitBox;
	[Export] private AnimationPlayer _animationInvincible;
	[Export] private int _health = 3;
	[Export] public float FallenOffY = 300.0f;


	private PlayerState _state = PlayerState.IDLE;
	private bool _isHurt;
	private bool _isInvincible;

	public bool IsStill => Mathf.IsZeroApprox(Velocity.X);
	public bool IsFalling => Velocity.Y > 0.0f;
	public bool OnFloor => IsOnFloor();
	public bool IsHurt => _isHurt;

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("shoot"))
		{
			var direction = _sprite.FlipH ? Vector2.Left : Vector2.Right;
			_shooter.Shoot(direction);
		}
	}

	public override void _EnterTree()
	{
		AddToGroup(GameConstants.GROUP_PLAYER);
	}

	public override void _Ready()
	{
        GD.Print("Player is ready.");
        
		_hitBox.AreaEntered += OnHitBoxAreaEntered;
		_hurtTimer.Timeout += OnHurtTimerTimeout;
		_animationInvincible.AnimationFinished += OnAnimationInvicibleFinished;
        
        CallDeferred(nameof(LateInit));
	}

	private void LateInit()
	{
        SignalHub.EmitPlayerHit(_health, false);
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity.Y += Gravity * (float)delta;
		}

		if (!_isHurt)
		{
			velocity = GetInput(velocity);
		}

		velocity.Y = Mathf.Clamp(velocity.Y, JumpVelocity, MaxFallVelocity);
		Velocity = velocity;

		MoveAndSlide();

		FallenOff();

		_label.Text = $"Velocity: {Velocity}\nState: {_state}";
	}

	private Vector2 GetInput(Vector2 velocity)
	{
		// Handle Jump.
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
			_jumpSound.Play();
		}

		if (Input.IsActionPressed("left"))
		{
			velocity.X = -RunSpeed;
			_sprite.FlipH = true;
		}
		else if (Input.IsActionPressed("right"))
		{
			velocity.X = RunSpeed;
			_sprite.FlipH = false;
		}
		else
		{
			velocity.X = 0.0f;
		}

		return velocity;
	}

	private void FallenOff()
	{
		// Check if the enemy has fallen off the screen
		if (GlobalPosition.Y > FallenOffY)
		{
			ReduceHealth(_health);
		}
	}

	private void ReduceHealth(int reduction)
	{
		_health -= reduction;
		GD.Print($"Player health: {_health}");
		SignalHub.EmitPlayerHit(_health, true);
	}

	private void PlayHurtJump()
	{
		_isHurt = true;
		_hurtTimer.Start();
		_hurtSound.Play();
		Velocity = HurtJumpVelocity;
	}

	private void ApplyHurt()
	{
		if (_isInvincible) return;
		PlayHurtJump();
		ReduceHealth(1);
		GoInvincible();
	}

	private void GoInvincible()
	{
		if (_isInvincible) return;
		_isInvincible = true;
		_animationInvincible.Play("invincible");
	}


	private void OnHitBoxAreaEntered(Area2D area)
	{
		CallDeferred(nameof(ApplyHurt));
	}

	private void OnHurtTimerTimeout()
	{
		_isHurt = false;
	}

	private void OnAnimationInvicibleFinished(StringName animName)
	{
		if (animName != "invincible") return;

		_isInvincible = false;
		_animationInvincible.Play("RESET");

		// AreaEntered is emitted only once while an area remains overlapping.
		// Check the current overlaps when invincibility ends so contact damage
		// can be applied again without requiring the enemy to leave and re-enter.
		foreach (var area in _hitBox.GetOverlappingAreas())
		{
			if (IsInstanceValid(area) && area.GetCollisionLayerValue(2))
			{
				CallDeferred(nameof(ApplyHurt));
				break;
			}
		}
	}
}
