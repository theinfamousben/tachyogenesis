using Godot;
using Tachyogenesis.Scripts.Interfaces;
using Tachyogenesis.Types;

namespace Tachyogenesis.Scripts.Entity.NPC;

public partial class Enemy : NPC
{
    private double _attackTimer;

    private CoordHist _coordHist;

    public Enemy()
    {
        NPCType = NPCType.Enemy;
        MaxHealth = 50;
    }
    public float DetectionRange { get; set; } = 600.0f;
    public float AttackRange { get; set; } = 40.0f;
    public float MoveSpeed { get; set; } = 100.0f;
    public float AttackCooldown { get; set; } = 2.0f;
    public float AttackDmg { get; set; } = 3.0f;
    public bool Hostile { get; set; } = true;

    public bool HasTarget { get; private set; }

    public override void _Ready()
    {
        AddToGroup("Enemy");
        base._Ready();
        _coordHist = new CoordHist(Position);
    }

    public override void _Process(double delta)
    {
        if (Controller?.TimeScale > 0)
        {
            _coordHist.Add(new CoordinatePair(Position.X, Position.Y, Controller.Elapsed));
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Controller?.Player == null || Controller.InCutscene || Mathf.IsZeroApprox(Controller.TimeScale))
        {
            HasTarget = false;
            return;
        }

        if (Controller.TimeScale < 0)
        {
            HasTarget = false;
            CoordinatePair? snapshot = _coordHist.GetLatestAtOrBefore(Controller.Elapsed);
            if (snapshot is not { } position) return;

            Position = new Vector2(position.x, position.y);
            _coordHist.RemoveAfter(Controller.Elapsed);
            return;
        }

        float physicsDelta = (float)delta;
        Velocity += GetGravity() * physicsDelta * Controller.FTimeScale;
        _attackTimer = Mathf.Max(0.0d, _attackTimer - delta);
        ScoutPlayer();

        if (HasTarget)
        {
            TargetPlayer();
        }
        else
        {
            Velocity = new Vector2(Mathf.MoveToward(Velocity.X, 0.0f, MoveSpeed * physicsDelta * Controller.FTimeScale), Velocity.Y);
        }

        if (HasTarget && GlobalPosition.DistanceTo(Controller.Player.GlobalPosition) <= AttackRange && _attackTimer <= 0.0)
        {
            Attack();
            _attackTimer = Mathf.Max(0.01f, AttackCooldown);
        }

        MoveAndSlide();
    }

    protected virtual void ScoutPlayer()
    {
        HasTarget = GlobalPosition.DistanceTo(Controller.Player.GlobalPosition) <= Mathf.Max(0.0f, DetectionRange) && Hostile;
    }

    protected virtual void TargetPlayer()
    {
        if (!HasTarget) return;

        Vector2 playerPosition = Controller.Player.GlobalPosition;
        if (GlobalPosition.DistanceTo(playerPosition) > AttackRange)
        {
            // Velocity = new Vector2(Mathf.MoveToward(Velocity.X, Mathf.Sign(playerPosition.X - GlobalPosition.X) * Mathf.Max(0.0f, MoveSpeed), Mathf.Max(0.0f, MoveSpeed) * (float)GetPhysicsProcessDeltaTime()), Velocity.Y);

            Vector2 velocity = Velocity;
            Vector2 dir = new(Mathf.Sign(playerPosition.X - GlobalPosition.X), 0);
            velocity.X = dir.X * MoveSpeed;
            Velocity = velocity;

        }
        else
        {
            Velocity = new Vector2(0.0f, Velocity.Y);
        }
    }

    protected virtual void Attack()
    {
        Controller.Player.TakeDamage(AttackDmg);
    }
}
