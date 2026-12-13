using Godot;

namespace Tachyogenesis.Scripts;

public partial class Trigger : Area2D
{
	public override void _Ready()
	{
		AddToGroup("Trigger");
		BodyEntered += body => Entered(body);
	}

	public virtual void Entered(Node2D body)
	{
		if (body is not Player player) return;
	}
}
