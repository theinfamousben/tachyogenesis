using System;
using Godot;
using Tachyogenesis.Types;

namespace Tachyogenesis.Scripts.Entity;

/**
 *
 * #### NOTICE FOR SETTING UP NEW ENTITIES ####
 *
 * Scene tree layout
 *  --> copy exactly or call GetNode() for each changed element or the script doesn't work ;-;
 *
 * Entity Node
 * |- [AnimatedSprite2D] Sprite
 * \ All other nodes you might desire
 *
 */

/// <summary>
/// The head class for all entities.
/// </summary>
public partial class Entity : CharacterBody2D, IFreezable
{
    public bool Interactable { get; protected init; }
    public bool InteractableHeld { get; protected init; }
    public float Health { get; private set; }
    public float MaxHealth { get; protected init; }
    public bool Invincible { get; set; }
    public bool Frozen { get; set; }

    // ----- Nodes -----
    public Controller Controller { get; protected set; }
    public AnimatedSprite2D Sprite { get; protected set; }
    public ShaderMaterial ShaderMaterial { get; protected set; }

    public float HeldInteractTimeout { get; protected init; } = 1;
    private bool _outlineEnabled = true;
    private float _interactTimer;

    protected Entity()
    {
        Invincible = false;
        Interactable = false;
    }

    public override void _Ready()
    {
        Health = MaxHealth;

        Controller = GetNode<Controller>("/root/Controller");
        if (Interactable) AddToGroup("Interactable");
        AddToGroup("Entity");
        Sprite = GetNode<AnimatedSprite2D>("Sprite");
        ShaderMaterial = (ShaderMaterial)Sprite.Material.Duplicate();
        Sprite.Material = ShaderMaterial;

        SetOutline(false);
    }

    public override void _Process(double delta)
    {
        if (Frozen) return;
        if (InteractableHeld) HeldProcess(delta);
    }

    public virtual void HeldProcess(double delta)
    {
        if (Input.IsActionPressed("interact"))
        {
            
        }
    }
    

    public virtual void SetHealth(float health)
    {
        Health = Mathf.Clamp(health, 0, MaxHealth);

        if (health <= 0)
        {
            Die();
        }
    }

    public virtual void ChangeHealth(float dHealth) => SetHealth(Health + dHealth);

    public virtual void TakeDamage(float dmg) => ChangeHealth(-dmg);

    public virtual void Die() => QueueFree();

    public virtual void Interact() { }

    public virtual void InteractHeld() { }

    public virtual void SetOutline(bool enabled, Color? pColor = null, bool showBorder = true, bool showHint = true)
    {
        var color = pColor ?? new Color(1, 1, 1, 1);

        if (enabled && showHint && !HasNode("KeyHint"))
        {
            if (HasNode("KeyHint")) return;

            var instance = GD.Load<PackedScene>("res://Prefabs/UI/KeyHint.tscn").Instantiate();
            instance.Name = "KeyHint";
            var spriteNode = instance.GetNode<AnimatedSprite2D>("AnimatedSprite2D");
            spriteNode.Scale = new Vector2(0.67f, 0.67f);
            spriteNode.Position = spriteNode.Position with { Y = -32f };
            spriteNode.Animation = KeyHint.InputToString[Controller.GameManager.InputMethod];
            spriteNode.Frame = KeyHint.GetKey("interact", Controller.GameManager.InputMethod);
            AddChild(instance);
        }

        else if (HasNode("KeyHint"))
        {
            GetNode<Node2D>("KeyHint").Free();
        }

        if (_outlineEnabled == enabled) return;

        _outlineEnabled = enabled;
        try
        {
            if (showBorder)
            {
                ShaderMaterial.SetShaderParameter("enabled", enabled);
                ShaderMaterial.SetShaderParameter("outline_color", color);
            }
        }
        catch (NullReferenceException)
        {
            ErrorHelper.ThrowOnce(Errors.OutlineMaterialNotSet, this.ToString());
        }
    }
}