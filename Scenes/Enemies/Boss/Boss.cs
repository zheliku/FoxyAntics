using Godot;
using System;

public partial class Boss : Node2D
{
	[Export] private AnimationTree _animationTree;
	[Export] private Area2D _trigger;
	[Export] private Shooter _shooter;
	[Export] private Node2D _visuals;
	[Export] private Area2D _hitBox;
    [Export] private int _health = 3;
    [Export] private int _scores = 20;
    
	protected Player PlayerRef;
    private AnimationNodeStateMachinePlayback _stateMachine;
    private Vector2 _initialPosition;
    private bool _invincible = false;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        PlayerRef = GetTree().GetFirstNodeInGroup(GameConstants.GROUP_PLAYER) as Player;

        if (PlayerRef == null)
        {
	        GD.PrintErr("Player not found in the scene tree.");
	        QueueFree();
        }
        
        _initialPosition = _visuals.Position;
        
        _trigger.AreaEntered += OnTriggerAreaEntered;
        _hitBox.AreaEntered += OnHitBoxAreaEntered;
        _animationTree.AnimationFinished += OnAnimationFinished;
        _stateMachine = (AnimationNodeStateMachinePlayback)_animationTree.Get("parameters/playback");
	}

	public void Shoot()
	{
        GD.Print("Shoot");
        _shooter.Shoot(_visuals.GlobalPosition.DirectionTo(PlayerRef.GlobalPosition));
	}
    
    public void ActivateHitBox()
	{
		_hitBox.Monitoring = true;
        _hitBox.Monitorable = true;
	}

	private void TweenHit()
	{
        var tween = CreateTween();
        tween.TweenProperty(_visuals, Node2D.PropertyName.Position.ToString(), _initialPosition, 1f).SetEase(Tween.EaseType.Out);
	}

	private void ReduceHealth()
	{
        _health--;
		GD.Print($"Boss health: {_health}");
		if (_health <= 0)
		{
			Die();
		}
	}
    
    private void Die()
	{
		GD.Print("Boss defeated!");
        SignalHub.EmitBossKilled();
        SignalHub.EmitScored(_scores);
		QueueFree();
	}

	private void TakeDamage()
	{
        if (_invincible)
			return;
        _invincible = true;
		GD.Print("TakeDamage");
        _stateMachine.Travel("hit");
        TweenHit();
        ReduceHealth();
	}

	private void OnTriggerAreaEntered(Area2D area)
	{
		_animationTree.Set("parameters/conditions/on_trigger", true);
        _trigger.AreaEntered -= OnTriggerAreaEntered;
	}

	private void OnHitBoxAreaEntered(Area2D area)
	{
        TakeDamage();
	}


	private void OnAnimationFinished(StringName animName)
	{
		if (animName == "hit")
		{
			_invincible = false;
		}
	}
}
