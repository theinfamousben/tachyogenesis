using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Tachyogenesis.Data;
using Tachyogenesis.Scripts.Entity.NPC;
using Tachyogenesis.Scripts.Entity.StaticInteractableObject;
using Tachyogenesis.Types;

namespace Tachyogenesis.Scripts;

public partial class Player : CharacterBody2D
{
	/*
	 * ######
	 * FIELDS
	 * ######
	 */
	
	[Signal] public delegate void HealthChangedEventHandler(float health);

	// ----- NODES -----
	private AnimatedSprite2D _sprite;
	private Controller _controller;
	
	// ----- MOVEMENT -----
	public float Speed { get; private set; } = 300.0f;
	public float JumpVelocity { get; private set; } = -400.0f;
	private Vector2 _direction = new(1, 0);
	private Vector2 _reach = new(100, 0);
	private Vector2 _origin;
	private CoordHist _coordHist;
    public bool MovementBlocked { get; set; } = false;
	
	// ----- COMBAT -----
	public float Health { get; private set; }
	public float MaxHealth { get; private init; } = 100f;
	public float BaseAttack { get; private set; } = 25;
	public float Pierce { get; private set; } = 1;
    private float _humanity;
    public float Humanity
    {
        get => _humanity;
        set => _humanity = Math.Clamp(value, 0, MaxHumanity);
    }
    public float MaxHumanity { get; private init; } = 50f;
    public const float HUMANITY_LOSS_CONSTANT = 1f;
    public float zeroHumanityHealthTimer;
    public bool Dead { get; private set; } = false;
	
	// ----- TIME MANIPULATION ----
	private const float TimeScaleSnapZone = 0.25f;
	private float _timeScaleTarget = 1f;
	private float _heldTimeScaleOrigin;
	private float _heldTimeScaleTarget;
	private bool _heldTimeScaleTargetReached;
	private bool _slowdownHeld;
	private bool _speedupHeld;
	// you'd think this is easy
    
    // ----- MISC -----
    public Inventory inventory = new();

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
		_origin = Position;
		_coordHist = new CoordHist(_origin);
		Health = MaxHealth; // in case controller isn't called for some reason
        Humanity = MaxHumanity;
    }

	public override void _Process(double delta)
    {
        zeroHumanityHealthTimer += (float)delta;
        
		UpdateTimeScale(delta);
		ProcessCameraMovement();
		UpdateTargetOutline();
		UpdateDirection();
        UpdateHumanity((float)delta);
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

		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("jump") && IsOnFloor() && CanMove())
		{
			velocity.Y = JumpVelocity;
		}

		Vector2 dir = CanMove()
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
		_coordHist.Add(new CoordinatePair(Position.X, Position.Y, _controller.Elapsed));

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

		if (@event.IsActionPressed("time_down") && !_slowdownHeld && !_speedupHeld)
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

		if (@event.IsActionPressed("time_up") && !_speedupHeld && !_slowdownHeld)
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
	private void UpdateDirection() => _sprite.FlipH = _direction.X < 0;

	private bool CanMove()
	{
		return !( MovementBlocked || Dead);
	}
	
	private void ProcessCameraMovement()
	{
		CoordinateRange clamps;
		try
		{
			clamps = Constants.MAX_CAMERA_CLAMPS[_controller.CurrentMap];
		}
		catch (KeyNotFoundException)
		{
			ErrorHelper.WarnOnceInScene(Errors.CameraClampsNotSet, this.ToString());
			clamps = new CoordinateRange();
		}

		_controller.Camera.Position = new Vector2
		(
			Mathf.Clamp (Position.X, clamps.x1, clamps.x2),
			Mathf.Clamp (Position.Y, clamps.y1, clamps.y2)
		);
	}
	
	
	private void Die()
	{
		Position = Vector2.Zero;
	}
	
	private void AttemptInteract()
	{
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
		List<Entity.Entity> targets = GetInteractables();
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

	private List<Entity.Entity> GetInteractables()
	{
		List<Entity.Entity> targets =
        [
            .. GetTree().GetNodesInGroup("Interactable").Cast<Entity.Entity>()
        ];

        return targets;
	}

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
		List<Enemy> targets = GetEnemies();
		List<Enemy> targetsWithinReach = [];

		foreach (Enemy e in targets)
		{
			if (IsWithinReach(e))
			{
				targetsWithinReach.Add(e);
			}
		}

		return targetsWithinReach;
	}

	private List<Node2D> SortClosestToPlayer(List<Node2D> nodes) =>
		[.. nodes.OrderBy(node => node.Position.DistanceTo(this.Position))];

	private List<Enemy> SortClosestToPlayer(List<Enemy> nodes) =>
		[.. nodes.OrderBy(node => node.Position.DistanceTo(this.Position))];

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
                closest.SetOutline(true, pColor: Colors.Gray, showHint: false);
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
        if (_controller.TimeScale < 1)
            Humanity -= Math.Abs(1 - _controller.FTimeScale) * delta * HUMANITY_LOSS_CONSTANT;
        else
            Humanity += delta;

        if (Humanity == MaxHumanity) zeroHumanityHealthTimer = 0;

        if (_humanity <= 0 && zeroHumanityHealthTimer >= 1) // cooldown
        {
            TakeDamage(1f);
            zeroHumanityHealthTimer = 0;
        }
    }

	public void SetHealth(float health, bool broadcast = true)
	{
		Health = Mathf.Clamp(health, 0, MaxHealth);
		if (broadcast) EmitSignalHealthChanged(Health);
		
		if (Health <= 0) Die();
	}

	public void ChangeHealth(float dHealth, bool broadcast = true) => SetHealth(Health + dHealth, broadcast);

	public void TakeDamage(float dmg)
	{
		float def = 0; // TODO: IMPLEMENT
		
		ChangeHealth(-(dmg - def));
	}

	public void Attack()
	{
		List<Enemy> targets = SortClosestToPlayer(GetEnemiesWithinReach());
		List<Enemy> targetsToHit = [];
		
		for (int i = 0; i < targets.Count; i++)
		{
			if (i >= Mathf.Floor(Pierce)) break;
			targetsToHit.Add(targets[i]);
		}

		foreach (Enemy e in targetsToHit)
		{
			e.TakeDamage(CalculateAttackDamage());
		}

	}

	// attack stuff goes here;
	public float CalculateAttackDamage()
	{
		return BaseAttack;
	}

    public void UseItem()
    {
    }
}
