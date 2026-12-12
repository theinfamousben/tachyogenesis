using Godot;
using Tachyogenesis.Types;

namespace Tachyogenesis.Scripts;

public partial class FallingBlock : RigidBody2D
{
	private Controller _controller;
	private Vector2 _origin;
	public Vector2 Velocity { get; set; }
	public CoordHist CoordHist { get; private set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_origin = Position;
		CoordHist = new CoordHist(_origin);
		Velocity = Vector2.Zero;
		_controller = GetNode<Controller>("/root/Controller");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_controller.TimeScale > 0)
			CoordHist.Add(new CoordinatePair(Position.X, Position.Y, _controller.Elapsed));
	}

	public override void _PhysicsProcess(double delta)
	{
		if (Mathf.IsZeroApprox(_controller.TimeScale))
		{
			Freeze = true;
		}
		else if (_controller.TimeScale < 0)
		{
			Freeze = true;
			var e = CoordHist.GetLatestAtOrBefore(_controller.Elapsed);
			if (e is not { } p) return;

			SetRewoundPosition(new Vector2(p.x, p.y));
			CoordHist.RemoveAfter(_controller.Elapsed);
		}
		else
		{
			Freeze = false;
			// LinearVelocity = Vector2.Zero;
			// AngularVelocity = 0;
			Sleeping = false;

			GravityScale = (float)_controller.TimeScale;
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
