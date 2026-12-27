using System.Collections.Generic;
using Godot;
using Tachyogenesis.Scripts.Interfaces;

namespace Tachyogenesis.Scripts.Entity.StaticInteractableObject;

/// <summary>
///     A door. :3
/// </summary>
public partial class Door : StaticInteractableObject,
    ICollisionOverridable
{

    private readonly Dictionary<(DoorSkin skin, DoorType type, bool open), int> _spriteFrameFromDoor = new()
    {
        { (DoorSkin.Facility, DoorType.Default, false), 0 },
        { (DoorSkin.Facility, DoorType.Default, true), 1 },
        { (DoorSkin.Facility, DoorType.Inset, false), 2 },
        { (DoorSkin.Facility, DoorType.Inset, true), 3 }
    };

    // --- Nodes ---
    private CollisionShape2D _collisionShape;
    // --- Bools ---
    [ExportGroup("Properties")]
    [Export] public bool Locked { get; set; }
    [Export] public bool IsOpen { get; set; }
    [Export] public bool Closable { get; set; } = true;
    [Export] public DoorSkin DoorSkin { get; set; } = DoorSkin.Facility;

    protected DoorType DoorType { get; init; } = DoorType.Default;
    public bool CollisionDisableOverride { get; set; }

    public override void _Ready()
    {
        base._Ready();

        // sprite = GetNode<AnimatedSprite2D>("Sprite");
        Sprite.Animation = "default";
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
        Sprite.Frame = _spriteFrameFromDoor[(DoorSkin, DoorType, true)];
        SetCollision(false);
    }

    public void Close()
    {
        Sprite.Frame = _spriteFrameFromDoor[(DoorSkin, DoorType, false)];
        SetCollision(true);
    }

    public void SetCollision(bool enabled)
    {
        if (DoorType == DoorType.Default) _collisionShape.Disabled = !CollisionDisableOverride && !enabled;
    }

    public void EnableCollision()
    {
        CollisionDisableOverride = false;
        _collisionShape.Disabled = IsOpen;
    }

    public void DisableCollision()
    {
        CollisionDisableOverride = true;
        _collisionShape.Disabled = true;
    }
}

public enum DoorType
{
    Default,
    Inset
}

public enum DoorSkin
{
    Facility
}
