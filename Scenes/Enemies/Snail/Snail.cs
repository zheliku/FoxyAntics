using Godot;
using System;

public partial class Snail : EnemyBase
{
    [Export] private RayCast2D _floorDetect;

    public override void _PhysicsProcess(double delta)
    {
        var velocity = Velocity;

        velocity.Y += Gravity * (float)delta;

        if (IsOnFloor())
        {
            velocity.X = AnimatedSprite2D.FlipH ? Speed : -Speed;
        }

        Velocity = velocity;

        MoveAndSlide();

        if (!_floorDetect.IsColliding() || IsOnWall())
        {
            Flip();
        }
    }

    private void Flip()
    {
        AnimatedSprite2D.FlipH = !AnimatedSprite2D.FlipH;
        _floorDetect.Position = new Vector2(
            _floorDetect.Position.X * -1,
            _floorDetect.Position.Y
        );
    }
}
