using Godot;
using System;

public partial class Shooter : Node2D
{
	[Export] private PackedScene _bulletScene;
    [Export] private float _speed = 50.0f;
    [Export] private float _shootDelay = 0.7f;
    [Export] private AudioStreamPlayer2D _sound;
    [Export] private Timer _shootTimer;
    
    private bool _canshoot = true;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        _shootTimer.Timeout += OnShootTimerTimeout;
        _shootTimer.WaitTime = _shootDelay;
	}

    private void OnShootTimerTimeout()
	{
        _canshoot = true;
	}

	public void Shoot(Vector2 direction)
	{
		if (!_canshoot) return;
        
		SignalHub.EmitCreateBullet(GlobalPosition, direction, _speed, _bulletScene);
		_sound.Play();
		_canshoot = false;
		// _shootTimer.Start(_shootDelay);
	}
}
