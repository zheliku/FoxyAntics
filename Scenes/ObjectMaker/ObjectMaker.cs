using Godot;
using System;

public partial class ObjectMaker : Node
{
    [Export] private PackedScene _explosionScene;
    [Export] private PackedScene _pickupScene;
    
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        SignalHub.Instance.OnCreateBullet += OnCreateBullet;
        SignalHub.Instance.OnCreateExplosion += OnCreateExplosion;
        SignalHub.Instance.OnCreatePickup += OnCreatePickup;
	}
    
    public override void _ExitTree()
    {
        SignalHub.Instance.OnCreateBullet -= OnCreateBullet;
		SignalHub.Instance.OnCreateExplosion -= OnCreateExplosion;
		SignalHub.Instance.OnCreatePickup -= OnCreatePickup;
    }

    private void OnCreateBullet(Vector2 position, Vector2 direction, float speed, PackedScene bulletScene)
    {
        var bullet = bulletScene.Instantiate<BulletBase>();
		bullet.Setup(position, direction, speed);
        CallDeferred(Node.MethodName.AddChild, bullet);
    }

    private void OnCreateExplosion(Vector2 position)
    {
        var explosion = _explosionScene.Instantiate<Explosion>();
		explosion.Position = position;
        CallDeferred(Node.MethodName.AddChild, explosion);
    }

    public void OnCreatePickup(Vector2 position)
    {
	    var pickup = _pickupScene.Instantiate<FruitPickup>();
	    pickup.Position = position;
	    CallDeferred(Node.MethodName.AddChild, pickup);
    }
}
