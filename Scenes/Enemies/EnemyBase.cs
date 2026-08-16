using Godot;
using System;

public partial class EnemyBase : CharacterBody2D
{
	[Export] protected VisibleOnScreenNotifier2D ScreenNotifier;
    [Export] protected AnimatedSprite2D AnimatedSprite2D;
    [Export] protected HitBox HitBox;
    
    [Export] protected float Speed = 30.0f;
    [Export] protected float Gravity = 800.0f;
    [Export] protected float FallenOffY = 800.0f;

    public override void _Ready()
    {
	    
    }

    public override void _Process(double delta)
    {
        // Check if the enemy has fallen off the screen
	    if (GlobalPosition.Y > FallenOffY)
	    {
		    CallDeferred(Node.MethodName.QueueFree);
	    }
    }
}
