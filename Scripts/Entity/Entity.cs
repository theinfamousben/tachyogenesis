using System;
using System.Collections.Generic;
using Godot;
using Tachyogenesis.Scripts.Entity.NPC;
using Tachyogenesis.Scripts.Interfaces;
using Tachyogenesis.Types;

namespace Tachyogenesis.Scripts.Entity;

// #### NOTICE FOR SETTING UP NEW ENTITIES ####
// 
// Scene tree layout
// --> copy exactly or call GetNode() for each changed element or the script doesn't work ;-;
// 
// Entity Node
// |- [AnimatedSprite2D] Sprite
// \ All other nodes you might desire

/// <summary>
///     The head class for all entities.
/// </summary>
public partial class Entity : CharacterBody2D,
    IFreezable,
    IPerishable
{
    public enum DmgSource
    {
        None,
        Player
    }
    
    private float _interactTimer;
    private bool _outlineEnabled = true;

    protected Entity()
    {
        Invincible = false;
        Interactable = false;
    }
    public bool Interactable { get; protected init; }
    public float Health { get; private set; }
    public float MaxHealth { get; protected init; }
    public bool Invincible { get; set; }

    // ----- Nodes -----
    public Controller Controller { get; protected set; }
    public AnimatedSprite2D Sprite { get; protected set; }
    public ShaderMaterial ShaderMaterial { get; protected set; }
    public bool Frozen { get; set; }

    public virtual void Die() => QueueFree();

    public override void _Ready()
    {
        Health = MaxHealth;

        Controller = GetNode<Controller>("/root/Controller");
        if (Interactable) AddToGroup("Interactable");
        if (this is ISaveLoadCandidate c)
        {
            AddToGroup("SaveLoadCandidate");
            c.SaveLoadId ??= $"{GetParent().Name}.{Name}";
        }

        AddToGroup("Entity");
        Sprite = GetNode<AnimatedSprite2D>("Sprite");
        ShaderMaterial = (ShaderMaterial)Sprite.Material.Duplicate();
        Sprite.Material = ShaderMaterial;

        SetOutline(false);
    }

    public override void _Process(double delta)
    {
        if (Frozen) return;
        if (this is ICollisionOverridable c)
        {
            if (Visible)
                c.EnableCollision();
            else
                c.DisableCollision();
        }
    }


    public virtual void SetHealth(float health, DmgSource source = 0)
    {
        Health = Mathf.Clamp(health, 0, MaxHealth);

        if (health <= 0)
        {
            if (source == DmgSource.Player)
            {
                Controller.GameManager.IncrementStat("entitiesKilled");
                if (this is Enemy)
                {
                    Controller.GameManager.IncrementStat("enemiesKilled");
                }
            }
            Die();
        }
    }

    public virtual void ChangeHealth(float dHealth, DmgSource source = 0)
    {
        SetHealth(Health + dHealth, source);
    }

    public virtual void TakeDamage(float dmg, DmgSource source = 0)
    {
        ChangeHealth(-dmg, source);
    }

    public virtual void Interact() { }

    public virtual void SetOutline(bool enabled, Color? pColor = null, bool showBorder = true, bool showHint = true)
    {
        Color color = pColor ?? new Color(1, 1, 1);

        if (enabled && showHint && !HasNode("KeyHint"))
        {
            if (HasNode("KeyHint")) return;

            Node instance = GD.Load<PackedScene>("res://Prefabs/UI/KeyHint.tscn").Instantiate();
            instance.Name = "KeyHint";
            var spriteNode = instance.GetNode<AnimatedSprite2D>("AnimatedSprite2D");
            spriteNode.Scale = new Vector2(0.67f, 0.67f);
            spriteNode.Position = spriteNode.Position with
            {
                Y = -32f
            };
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
            ErrorHelper.ThrowOnce(ErrorEnums.OutlineMaterialNotSet, ToString());
        }
    }
}
