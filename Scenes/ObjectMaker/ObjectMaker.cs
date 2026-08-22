using Godot;
using System;

public partial class ObjectMaker : Node
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        SignalHub.Instance.OnCreateBullet += OnCreateBullet;
	}

    private void OnCreateBullet(Vector2 position, Vector2 direction, float speed, PackedScene bulletScene)
    {
        var bullet = bulletScene.Instantiate<BulletBase>();
		bullet.Setup(position, direction, speed);
        CallDeferred(Node.MethodName.AddChild, bullet);
    }
}
