using Godot;
using Tachyogenesis.Types;

namespace Tachyogenesis.Scripts.PhysicsObject;

public partial class PhysicsObject : RigidBody2D, IFreezable
{
    protected Controller controller;
    protected Vector2 origin;
    public Vector2 Velocity { get; set; }
    public CoordHist CoordHist { get; protected set; }
    public bool Frozen { get; set; }

    public override void _Ready()
    {
        AddToGroup("PhysicsObject");
        origin = Position;
        CoordHist = new CoordHist(origin);
        Velocity = Vector2.Zero;
        controller = GetNode<Controller>("/root/Controller");
    }

    public override void _Process(double delta) { }

    public override void _PhysicsProcess(double delta)
    {
        if (Frozen)
        {
            Freeze = true;
            return;
        }
        else
        {
            Freeze = false;
        }
    }
}
