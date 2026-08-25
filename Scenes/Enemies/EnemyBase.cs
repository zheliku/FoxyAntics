using Godot;
using System;

public partial class EnemyBase : CharacterBody2D
{
	[Export] protected VisibleOnScreenNotifier2D ScreenNotifier;
	[Export] protected AnimatedSprite2D AnimatedSprite2D;
	[Export] protected Area2D HitBox;
	[Export] protected Timer Timer;

	[Export] protected int _scores = 5;
	[Export] protected float Speed = 30.0f;
	[Export] protected float Gravity = 800.0f;
	[Export] protected float FallenOffY = 800.0f;

	protected Player PlayerRef;

	public override void _Ready()
	{
		PlayerRef = GetTree().GetFirstNodeInGroup(GameConstants.GROUP_PLAYER) as Player;

		if (PlayerRef == null)
		{
			GD.PrintErr("Player not found in the scene tree.");
			QueueFree();
		}

		ScreenNotifier.ScreenEntered += OnScreenEntered;
		Timer.Timeout += OnTimeOut;
		HitBox.AreaEntered += OnHitBoxAreaEntered;
	}

	public override void _Process(double delta)
	{
		FallenOff();
	}

	private void FallenOff()
	{
		// Check if the enemy has fallen off the screen
		if (GlobalPosition.Y > FallenOffY)
		{
			CallDeferred(Node.MethodName.QueueFree);
		}
	}

	protected Vector2 ApplyGravity(double delta)
	{
		var velocity = Velocity;
		velocity.Y += Gravity * (float)delta;
		return velocity;
	}

	protected virtual void Flip()
	{
		AnimatedSprite2D.FlipH = PlayerRef.GlobalPosition.X > GlobalPosition.X;
	}

	public void Die()
	{
		SignalHub.EmitCreateExplosion(GlobalPosition);
		SignalHub.EmitCreatePickup(GlobalPosition);
		SignalHub.EmitScored(_scores);
		QueueFree();
	}

	protected virtual void OnScreenEntered()
	{
		GD.Print("OnScreenEntered");
		Timer.Start();
		ScreenNotifier.ScreenEntered -= OnScreenEntered;
	}

	protected virtual void OnTimeOut()
	{
		GD.Print("OnTimeOut");
	}

	private void OnHitBoxAreaEntered(Area2D area)
	{
		Die();
	}
}
