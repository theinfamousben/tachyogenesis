using Godot;
using Tachyogenesis.Scripts.Interfaces;
using Tachyogenesis.Types;

namespace Tachyogenesis.Scripts.PhysicsObject;

public partial class PhysicsObject : RigidBody2D, IFreezable
{
    protected Controller Controller;
    protected Vector2 Origin;
    public Vector2 Velocity { get; set; }
    public CoordHist CoordHist { get; protected set; }
    public bool Frozen { get; set; }

    public override void _Ready()
    {
        AddToGroup("PhysicsObject");
        if (this is ISaveLoadCandidate) AddToGroup("SaveLoadCandidate");
        Origin = Position;
        CoordHist = new CoordHist(Origin);
        Velocity = Vector2.Zero;
        Controller = GetNode<Controller>("/root/Controller");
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
