using Godot;

namespace Tachyogenesis.Scripts;

public partial class Trigger : Area2D
{
    private bool _triggered;
    // [ExportGroup("Properties")]
    [Export] public bool TriggerOnce { get; set; }

    public override void _Ready()
    {
        AddToGroup("Trigger");
        BodyEntered += body =>
        {
            if (TriggerOnce && _triggered) return;
            if (body is not Player) return;
            Entered(body);
            _triggered = true;
        };
    }

    public virtual void Entered(Node2D body) { }
}
