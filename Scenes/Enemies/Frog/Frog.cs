using Godot;
using System;

public partial class Frog : EnemyBase
{
	public static readonly Vector2 JumpVelocityR = new(100.0f, -150.0f);
	public static readonly Vector2 JumpVelocityL = new(-100.0f, -150.0f);

	private bool _jump;

	public override void _Ready()
	{
		base._Ready();
        Timer.OneShot = true;
        Timer.WaitTime = GD.RandRange(2.0f, 4.0f);
	}

	public override void _PhysicsProcess(double delta)
	{
		var velocity = ApplyGravity(delta);
		Velocity = velocity;
        
        ApplyJump();
		MoveAndSlide();
		Flip();
        
        if (IsOnFloor())
		{
			AnimatedSprite2D.Play("frog_idle");
            Velocity = Vector2.Zero;
		}
	}

	protected override void OnTimeOut()
	{
		base.OnTimeOut();
		_jump = true;
	}

	private void ApplyJump()
	{
		if (_jump && IsOnFloor())
		{
			AnimatedSprite2D.Play("frog_jump");
            
            Velocity = AnimatedSprite2D.FlipH ? JumpVelocityR : JumpVelocityL;
            
			_jump = false;
            
            Timer.Start(GD.RandRange(2.0f, 4.0f));
		}
	}
}
