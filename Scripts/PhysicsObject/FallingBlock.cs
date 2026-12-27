using Godot;
using Tachyogenesis.Types;

namespace Tachyogenesis.Scripts.PhysicsObject;

public partial class FallingBlock : PhysicsObject
{

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        base._Ready();
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        if (Controller.TimeScale > 0)
            CoordHist.Add(new CoordinatePair(Position.X, Position.Y, Controller.Elapsed));
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);

        if (Frozen) return;

        if (Mathf.IsZeroApprox(Controller.TimeScale))
        {
            Freeze = true;
        }
        else if (Controller.TimeScale < 0)
        {
            Freeze = true;
            CoordinatePair? e = CoordHist.GetLatestAtOrBefore(Controller.Elapsed);
            if (e is not { } p) return;

            SetRewoundPosition(new Vector2(p.x, p.y));
            CoordHist.RemoveAfter(Controller.Elapsed);
        }
        else
        {
            Freeze = false;
            // LinearVelocity = Vector2.Zero;
            // AngularVelocity = 0;
            Sleeping = false;

            GravityScale = (float)Controller.TimeScale;
        }
    }

    private void SetRewoundPosition(Vector2 position)
    {
        Position = position;
        LinearVelocity = Vector2.Zero;
        AngularVelocity = 0;
        Sleeping = true;

        PhysicsServer2D.BodySetState(
            GetRid(),
            PhysicsServer2D.BodyState.Transform,
            GlobalTransform
        );
    }
}
