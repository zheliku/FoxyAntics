using Godot;
using System;

public partial class SignalHub : Node
{
    public static SignalHub Instance { get; private set; }

    [Signal] public delegate void OnCreateBulletEventHandler(Vector2 position, Vector2 direction, float speed, PackedScene bulletScene);

    public override void _Ready()
    {
        Instance = this;
    }

    public void EmitCreateBullet(Vector2 position, Vector2 direction, float speed, PackedScene bulletScene)
    {
        EmitSignal(SignalName.OnCreateBullet, position, direction, speed, bulletScene);
    }
}
