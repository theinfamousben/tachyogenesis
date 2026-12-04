using Godot;

namespace Tachyogenesis.Scripts.Entity.StaticInteractableObject;

public partial class Door : StaticInteractableObject
{
	// --- Bools ---
	[ExportGroup("Properties")]
	[Export] public bool Locked { get; set; } = false;
	[Export] public bool IsOpen { get; set; } = false;
	[Export] public bool Closable { get; set; } = true;
	
	// --- Nodes ---
	private CollisionShape2D _collisionShape;

	public override void _Ready()
	{
        base._Ready();
        
		// sprite = GetNode<AnimatedSprite2D>("Sprite");
		_collisionShape = GetNode<CollisionShape2D>("CollisionShape2D");

		// Set up Door State
		if (IsOpen) 
			Open();
		else 
			Close();
	}

	public override void Interact()
	{
		if (Locked) return;

		if (IsOpen && Closable)
		{
			Close();
		}
		else
		{
			Open();
		}
        
        IsOpen = !IsOpen;
	}

	public void Open()
	{
		Sprite.Frame = (int)DoorState.Open;
		_collisionShape.Disabled = true;
	}

	public void Close()
	{
		Sprite.Frame = (int)DoorState.Closed;
		_collisionShape.Disabled = false;
	}
	
	public enum DoorType
	{
		
	}

	public enum DoorState
	{
		Closed,
		Open
	}
}
