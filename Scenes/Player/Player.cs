using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export(PropertyHint.Range, "0,1000,1")]
	public float Speed = 120.0f;

	[Export(PropertyHint.Range, "-1000,0,1")]
	public float JumpVelocity = -360.0f;
    
    [Export(PropertyHint.Range, "0,1000,1")]
    public float MaxFallVelocity = 400.0f;

	[Export] private Sprite2D _sprite2D;
	[Export] private AudioStreamPlayer2D _sound;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		velocity.X = 0;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
            SoundManager.PlayClip(_sound, SoundManager.SOUND_JUMP);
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
	}
}
