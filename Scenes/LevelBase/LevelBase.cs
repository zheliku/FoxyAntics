using Godot;
using System;

public partial class LevelBase : Node2D
{
	[Export] private PackedScene _bulletScene;
    // [Export] private Shooter _shooter;
    
	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed("quit"))
		{
			GameManager.ChangeToMain();
		}
        if (@event.IsActionPressed("test"))
		{
			// _shooter.Shoot(new(1, 0));
		}
	}
}
