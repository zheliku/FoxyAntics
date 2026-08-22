using Godot;
using System;

public partial class Eagle : EnemyBase
{
    private readonly Vector2 _flyVelocity = new(35.0f, 15.0f);

    private Vector2 _flyDirection = Vector2.Zero;

    public override void _PhysicsProcess(double delta)
    {
        Velocity = _flyDirection;
        MoveAndSlide();
    }

    protected override void OnScreenEntered()
    {
        base.OnScreenEntered();
        AnimatedSprite2D.Play("eagle");
        FlyToPlayer();
    }

    protected override void OnTimeOut()
    {
        base.OnTimeOut();
        FlyToPlayer();
    }

    private void FlyToPlayer()
    {
        Flip();
        
        float xDirection = AnimatedSprite2D.FlipH ? 1.0f : -1.0f;
        _flyDirection = new Vector2(xDirection * _flyVelocity.X, _flyVelocity.Y);
    }
}
