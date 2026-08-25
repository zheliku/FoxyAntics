using Godot;
using System;

public partial class SignalHub : Node
{
	public static SignalHub Instance { get; private set; }

	[Signal] 
	public delegate void OnCreateBulletEventHandler(Vector2 position, Vector2 direction, float speed, PackedScene bulletScene);
	
	[Signal]
	public delegate void OnCreateExplosionEventHandler(Vector2 position);
	
	[Signal]
	public delegate void OnCreatePickupEventHandler(Vector2 position);
    
    [Signal]
    public delegate void OnBossKilledEventHandler();
    
    [Signal]
    public delegate void OnLevelCompletedEventHandler(bool win);
    
    [Signal]
    public delegate void OnScoredEventHandler(int scores);
    
    [Signal]
    public delegate void OnPlayerHitEventHandler(int health, bool shake);
    

	public override void _Ready()
	{
		Instance = this;
	}

	public static void EmitCreateBullet(Vector2 position, Vector2 direction, float speed, PackedScene bulletScene)
	{
		Instance.EmitSignal(SignalName.OnCreateBullet, position, direction, speed, bulletScene);
	}
	
	public static void EmitCreateExplosion(Vector2 position)
	{
		Instance.EmitSignal(SignalName.OnCreateExplosion, position);
	}
	
	public static void EmitCreatePickup(Vector2 position)
	{
		Instance.EmitSignal(SignalName.OnCreatePickup, position);
	}
    
    public static void EmitBossKilled()
	{
		Instance.EmitSignal(SignalName.OnBossKilled);
	}
    
    public static void EmitLevelCompleted(bool win)
	{
		Instance.EmitSignal(SignalName.OnLevelCompleted, win);
	}

    public static void EmitScored(int scores)
	{
		Instance.EmitSignal(SignalName.OnScored, scores);
	}
    
    public static void EmitPlayerHit(int health, bool shake)
	{
		Instance.EmitSignal(SignalName.OnPlayerHit, health, shake);
	}
}
