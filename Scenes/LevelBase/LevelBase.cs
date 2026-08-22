using Godot;
using System;

public partial class LevelBase : Node2D
{
	[Export] private PackedScene _bulletScene;
    
	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed("quit"))
		{
			GameManager.ChangeToMain();
		}
        if (@event.IsActionPressed("test"))
		{
			SignalHub.Instance.EmitCreateBullet(new(150, 50), new(1, 0), 100.0f, _bulletScene);
		}
	}
}
