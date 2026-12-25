using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Godot.Collections;
using Tachyogenesis.Data;
using Tachyogenesis.Scripts.Entity.NPC;
using Tachyogenesis.Scripts.Entity.StaticInteractableObject;
using Tachyogenesis.Scripts.Interfaces;
using Tachyogenesis.Types;

namespace Tachyogenesis.Scripts;

public partial class Player : CharacterBody2D,
    IPerishable,
    ISaveLoadCandidate
{
    [Signal] public delegate void HealedEventHandler();
    /*
     * ######
     * FIELDS
     * ######
     */

    // ----- SIGNALS -----
    [Signal] public delegate void HealthChangedEventHandler(float health);
    [Signal] public delegate void PlayerDiedEventHandler();
    [Signal] public delegate void TookDamageEventHandler();
    public const float HUMANITY_LOSS_CONSTANT = 1f;
    private const float TimeScaleSnapZone = 0.2f;
    // you'd think this is easy

    // ----- MISC -----
    public Inventory Inventory = new();
    public float RegenTimer;
    public float TimeSinceLastDamaged;
    public float ZeroHumanityHealthTimer;
    private bool _canWallJump;
    private Controller _controller;
    private Vector2 _direction = new(1, 0);
    private float _health;
    private float _heldTimeScaleOrigin;
    private float _heldTimeScaleTarget;
    private bool _heldTimeScaleTargetReached;

    // ----- HUMANITY -----
    private float _humanity;
    private Vector2 _reach = new(100, 0);
    private bool _slowdownHeld;
    private bool _speedupHeld;

    // ----- NODES -----
    private AnimatedSprite2D _sprite;
    private float _timeScaleTarget = 1f;

    // ----- MOVEMENT -----
    public float Speed { get; private set; } = 300.0f;
    public float JumpVelocity { get; private set; } = -400.0f;
    // private Vector2 _origin;
    // private CoordHist _coordHist;
    public bool MovementBlocked { get; set; } = false;

    // ----- HEALTH -----
    public bool IsDead { get; private set; }
    public bool Invincible { get; set; }
    public float Health
    {
        get => _health;
        set => _health = Math.Clamp(value, 0, MaxHealth);
    }
    public float MaxHealth { get; } = 100f;
    public float RegenThreshold { get; } = 10;

    // ----- COMBAT -----
    public float BaseAttack { get; private set; } = 25;
    public float Pierce { get; private set; } = 1;
    public float Humanity
    {
        get => _humanity;
        set => _humanity = Math.Clamp(value, 0, MaxHumanity);
    }
    public float MaxHumanity { get; } = 50f;
    public bool CanLoseHumanity { get; set; } = true;

    // ----- TIME MANIPULATION ----
    public bool CanManipulateTime { get; set; } = true;
    public Vector2 SpawnPoint { get; set; }


    public void Die()
    {
        Position = Vector2.Zero;
        IsDead = true;
        EmitSignalPlayerDied();
    }
    public string SaveLoadId { get; set; } = "player";

    public void UpdateSaveDataList(ref Dictionary data)
    {
        data.Add(SaveLoadId, new Dictionary
        {
            {
                "health", Health
            },
            {
                "humanity", Humanity
            },
            {
                "inventory", Inventory.ToDict()
            }
        });
    }

    public void SetData(Dictionary data)
    {
        if (data.TryGetValue("health", out var health))
            Health = (float)health;
        if (data.TryGetValue("humanity", out var humanity))
            Humanity = (float)humanity;
        if (data.TryGetValue("inventory", out var inventory))
            Inventory.LoadDict((Dictionary)inventory);
    }

    /*
     * #######
     * METHODS
     * #######
     */

    // ----- GODOT -----
    public override void _Ready()
    {
        _controller = GetNode<Controller>("/root/Controller");
        _sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

        AddToGroup("SaveLoadCandidate");
        // _origin = Position;
        // _coordHist = new CoordHist(_origin);
        SpawnPoint = Position;
        Health = MaxHealth; // in case controller isn't called for some reason
        Humanity = MaxHumanity;
    }

    public override void _Process(double delta)
    {
        ZeroHumanityHealthTimer += (float)delta;
        TimeSinceLastDamaged += (float)delta;

        UpdateTimeScale(delta);
        ProcessCameraMovement();
        UpdateTargetOutline();
        UpdateSpriteDirection();
        UpdateHumanity((float)delta);
        UpdateRegeneration((float)delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        // if (controller.TimeScale < 0)
        // {
        // 	var snapshot = coordHist.GetLatestAtOrBefore(controller.Elapsed);
        // 	if (snapshot is { } position)
        // 		Position = new Vector2(position.x, position.y);
        // 	coordHist.RemoveAfter(controller.Elapsed);
        // 	Velocity = Vector2.Zero;
        // 	return;
        // }

        if (IsOnFloor())
        {
            _canWallJump = true;
        }

        var velocity = Velocity;

        // Add the gravity.
        if (!IsOnFloor())
        {
            velocity += GetGravity() * (float)delta;
        }

        // Handle Jump.
        if (Input.IsActionJustPressed("jump") && CanMove())
        {
            if (IsOnFloor())
            {
                velocity.Y = JumpVelocity;
            }
            else if (IsOnWall() && _canWallJump)
            {
                velocity.Y = JumpVelocity;
                _canWallJump = false;
            }
        }

        var dir = CanMove()
            ? Input.GetVector("move_left", "move_right", "ui_down", "ui_up")
            : Vector2.Zero;

        if (dir != Vector2.Zero)
        {
            velocity.X = dir.X * Speed;
            _direction = dir;
        }
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
        }

        Velocity = velocity;
        MoveAndSlide();
        // _coordHist.Add(new CoordinatePair(Position.X, Position.Y, _controller.Elapsed));

        if (Position.Y > 5000) Die();
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("interact"))
        {
            AttemptInteract();
        }

        if (@event.IsActionPressed("attack"))
        {
            Attack();
        }

        if
        (
            @event.IsActionPressed("time_down") &&
            !_slowdownHeld &&
            !_speedupHeld &&
            Inventory.HasTachyoConverter &&
            CanManipulateTime
        )
        {
            _slowdownHeld = true;
            _heldTimeScaleOrigin = GetTimeScaleStage(_controller.TimeScale);
            _heldTimeScaleTarget = _heldTimeScaleOrigin > 0f ? 0f : -1f;
            _heldTimeScaleTargetReached = false;
            _timeScaleTarget = _heldTimeScaleTarget;
        }

        if (@event.IsActionReleased("time_down") && _slowdownHeld)
        {
            _slowdownHeld = false;
            _timeScaleTarget = _heldTimeScaleTargetReached
                ? _heldTimeScaleTarget
                : _heldTimeScaleOrigin;
            if (!_heldTimeScaleTargetReached)
                _controller.TimeScale = _heldTimeScaleOrigin;
        }

        if
        (
            @event.IsActionPressed("time_up") &&
            !_speedupHeld &&
            !_slowdownHeld &&
            Inventory.HasTachyoConverter &&
            CanManipulateTime
        )
        {
            _speedupHeld = true;
            _heldTimeScaleOrigin = GetTimeScaleStage(_controller.TimeScale);
            _heldTimeScaleTarget = _heldTimeScaleOrigin < 0f ? 0f : 1f;
            _heldTimeScaleTargetReached = false;
            _timeScaleTarget = _heldTimeScaleTarget;
        }

        if (@event.IsActionReleased("time_up") && _speedupHeld)
        {
            _speedupHeld = false;
            _timeScaleTarget = _heldTimeScaleTargetReached
                ? _heldTimeScaleTarget
                : _heldTimeScaleOrigin;
            if (!_heldTimeScaleTargetReached)
                _controller.TimeScale = _heldTimeScaleOrigin;
        }
    }

    // ----- MOVEMENT -----
    private void UpdateSpriteDirection() => _sprite.FlipH = _direction.X switch
    {
        < 0 => true,
        > 0 => false,
        _ => _sprite.FlipH
    };

    private bool CanMove() => !(MovementBlocked || IsDead);

    private void ProcessCameraMovement()
    {
        CoordinateRange clamps;
        try
        {
            clamps = Constants.MAX_CAMERA_CLAMPS[_controller.CurrentMap];
        }
        catch (KeyNotFoundException)
        {
            ErrorHelper.WarnOnceInScene(Errors.CameraClampsNotSet, ToString());
            clamps = new CoordinateRange();
        }

        _controller.Camera.Position = new Vector2
        (
            Mathf.Clamp(Position.X, clamps.X1, clamps.X2),
            Mathf.Clamp(Position.Y, clamps.Y1, clamps.Y2)
        );
    }

    private void AttemptInteract()
    {
        // find a better way to handle this
        if (_controller.InCutscene) return;
        var targets = GetInteractablesWithinReach();

        if (targets.Count < 1) return;
        var closest = GetClosestTarget(targets);

        // ReSharper disable once PossibleNullReferenceException
        // closest will never be null
        closest.Interact();
    }

    private Entity.Entity GetClosestTarget(List<Entity.Entity> targets)
    {
        Entity.Entity closest = null;
        foreach (var node in targets)
        {
            if (node is not Entity.Entity { Interactable: true } e) continue;
            if (closest == null || node.Position.DistanceTo(Position) < closest.Position.DistanceTo(Position))
            {
                closest = e;
            }
        }

        return closest;
    }

    private List<Entity.Entity> GetInteractablesWithinReach()
    {
        var targets = GetInteractables();
        List<Entity.Entity> targetsWithinReach = [];

        foreach (var target in targets)
        {
            if (IsWithinReach(target))
            {
                targetsWithinReach.Add(target);
            }
        }

        return targetsWithinReach;
    }

    // holy yap
    private bool IsWithinReach(Node2D target) => Mathf.Abs(target.Position.X - Position.X) <= _reach.X &&
                                                 (target.Position.X - Position.X) * _direction.X >= 0;

    private List<Entity.Entity> GetInteractables() => _controller.GetNodesInGroup<Entity.Entity>("Interactable");

    private List<Enemy> GetEnemies()
    {
        List<Enemy> targets = [];

        foreach (var node in GetTree().GetNodesInGroup("Enemy"))
        {
            var e = node as Enemy;
            targets.Add(e);
        }

        return targets;
    }

    private List<Enemy> GetEnemiesWithinReach()
    {
        var targets = GetEnemies();
        List<Enemy> targetsWithinReach = [];

        foreach (var e in targets)
        {
            if (IsWithinReach(e))
            {
                targetsWithinReach.Add(e);
            }
        }

        return targetsWithinReach;
    }

    private List<Node2D> SortClosestToPlayer(List<Node2D> nodes) =>
        [.. nodes.OrderBy(node => node.Position.DistanceTo(Position))];

    private List<Enemy> SortClosestToPlayer(List<Enemy> nodes) =>
        [.. nodes.OrderBy(node => node.Position.DistanceTo(Position))];

    private void UpdateTargetOutline()
    {
        var targets = GetInteractables();
        foreach (var target in targets)
        {
            if (target is not { } e) continue;
            e.SetOutline(false);
        }

        if (targets.Count < 1) return;
        var closest = GetClosestTarget(targets);
        if (IsWithinReach(closest))
        {
            if (closest is Door { Locked: true } || closest is Door { Closable: false, IsOpen: true } || !closest.Interactable)
            {
                closest.SetOutline(true, Colors.Gray, showHint: false);
            }
            else
            {
                closest.SetOutline(true);
            }
        }
    }

    private static float GetTimeScaleStage(double scale)
    {
        float absDistanceToZero = Mathf.Abs((float)scale);
        float absDistanceToOne = Mathf.Abs((float)scale - 1f);
        float absDistanceToNegativeOne = Mathf.Abs((float)scale + 1f);

        if (absDistanceToZero <= absDistanceToOne && absDistanceToZero <= absDistanceToNegativeOne)
            return 0f;
        if (absDistanceToOne < absDistanceToNegativeOne)
            return 1f;
        return -1f;
    }

    private void UpdateTimeScale(double delta)
    {
        float t = 1 - Mathf.Exp(-1.5f * (float)delta);
        _controller.TimeScale += (_timeScaleTarget - _controller.TimeScale) * t;

        if ((_slowdownHeld || _speedupHeld) &&
            Mathf.Abs(_heldTimeScaleTarget - _controller.TimeScale) <= TimeScaleSnapZone)
        {
            _controller.TimeScale = _heldTimeScaleTarget;
            _heldTimeScaleTargetReached = true;
        }
    }

    private void UpdateHumanity(float delta)
    {
        if (_controller.TimeScale < 1 && CanLoseHumanity)
            Humanity -= Math.Abs(1 - _controller.FTimeScale) * delta * HUMANITY_LOSS_CONSTANT;
        else
            Humanity += delta;

        // ReSharper disable once CompareOfFloatsByEqualityOperator
        if (Humanity == MaxHumanity) ZeroHumanityHealthTimer = 0;

        if (_humanity <= 0 && ZeroHumanityHealthTimer >= 1) // cooldown
        {
            TakeDamage(3f);
            ZeroHumanityHealthTimer = 0;
        }
    }

    public void SetHealth(float newHealth)
    {
        if (IsDead) return;

        if (newHealth < Health) TimeSinceLastDamaged = 0f;
        Health = newHealth;
        EmitSignalHealthChanged(Health);

        if (Health <= 0 && !IsDead) Die();
    }

    public void ChangeHealth(float dHealth) => SetHealth(Health + dHealth);

    public void TakeDamage(float dmg, DamageType? damageType = null)
    {
        if (Invincible) return;

        TimeSinceLastDamaged = 0;

        // Stops the player from healing if Defense > Damage
        ChangeHealth(Mathf.Min(0, -dmg + CalculateDefense(damageType)));
    }

    public void Heal(float amount)
    {
        ChangeHealth(amount);
    }

    public float CalculateDefense(DamageType? dType)
    {
        if (dType is null) return 0f;

        float d = 0;

        // TODO: Iterate through all equipped items / armor / active effects and add applicable defense

        return d;
    }

    public void Attack()
    {
        var targets = SortClosestToPlayer(GetEnemiesWithinReach());
        List<Enemy> targetsToHit = [];

        for (int i = 0; i < targets.Count && i <= Math.Floor(Pierce); i++)
        {
            targetsToHit.Add(targets[i]);
        }

        foreach (var e in targetsToHit)
        {
            e.TakeDamage(CalculateAttackDamage());
        }

    }

    public void UpdateRegeneration(float delta)
    {
        if (!(TimeSinceLastDamaged >= RegenThreshold)) return;
        if (RegenTimer >= 2.5f)
        {
            Heal(3f);
            RegenTimer = 0;
        }

        RegenTimer += delta;
    }

    // attack stuff goes here;
    public float CalculateAttackDamage() => BaseAttack;

    public void UseItem()
    {
        throw new NotImplementedException();
    }
}
