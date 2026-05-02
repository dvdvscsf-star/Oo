using Godot;
using SanabiClone.Core;

namespace SanabiClone.Enemy;

public partial class EnemyController : CharacterBody2D
{
    [Export] public NodePath PlayerPath { get; set; }
    [Export] public float ChaseDistance { get; set; } = 320.0f;
    [Export] public float TelegraphDuration { get; set; } = 0.4f;

    private CharacterBody2D _player;
    private EnemyState _state = EnemyState.Patrol;
    private float _telegraphTimer;

    public override void _Ready()
    {
        _player = GetNode<CharacterBody2D>(PlayerPath);
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        UpdateState(dt);
        MoveAndSlide();
    }

    private void UpdateState(float dt)
    {
        float distance = GlobalPosition.DistanceTo(_player.GlobalPosition);

        switch (_state)
        {
            case EnemyState.Patrol:
                Velocity = new Vector2(GameConstants.ENEMY_PATROL_SPEED, Velocity.Y);
                if (distance <= ChaseDistance)
                {
                    _state = EnemyState.Chase;
                }
                break;

            case EnemyState.Chase:
                float direction = Mathf.Sign(_player.GlobalPosition.X - GlobalPosition.X);
                Velocity = new Vector2(direction * GameConstants.ENEMY_CHASE_SPEED, Velocity.Y);

                if (distance <= GameConstants.ENEMY_ATTACK_RANGE)
                {
                    _state = EnemyState.Telegraph;
                    _telegraphTimer = TelegraphDuration;
                    EventBus.Instance?.EmitEnemyTelegraphStarted(this);
                }
                break;

            case EnemyState.Telegraph:
                Velocity = new Vector2(0.0f, Velocity.Y);
                _telegraphTimer -= dt;
                if (_telegraphTimer <= 0.0f)
                {
                    _state = EnemyState.Attack;
                }
                break;

            case EnemyState.Attack:
                EventBus.Instance?.EmitEnemyAttackExecuted(this);
                _state = EnemyState.Chase;
                break;
        }
    }
}
