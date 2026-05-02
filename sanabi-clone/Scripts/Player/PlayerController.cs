using Godot;
using SanabiClone.Core;

namespace SanabiClone.Player;

public partial class PlayerController : CharacterBody2D
{
    [Export] public NodePath HookRayPath { get; set; }

    private RayCast2D _hookRay;
    private PlayerState _state = PlayerState.Idle;
    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private bool _isHooked;
    private Vector2 _hookPoint;

    public override void _Ready()
    {
        _hookRay = GetNode<RayCast2D>(HookRayPath);
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        HandleTimers(dt);
        ApplyGravity(dt);
        HandleInput(dt);
        HandleState();

        Velocity = MoveAndSlideWithHook(Velocity, dt);
        MoveAndSlide();
    }

    private void HandleTimers(float dt)
    {
        if (IsOnFloor())
        {
            _coyoteTimer = GameConstants.COYOTE_TIME;
        }
        else
        {
            _coyoteTimer = Mathf.Max(0.0f, _coyoteTimer - dt);
        }

        _jumpBufferTimer = Mathf.Max(0.0f, _jumpBufferTimer - dt);
    }

    private void ApplyGravity(float dt)
    {
        if (!IsOnFloor())
        {
            Velocity += Vector2.Down * GameConstants.PLAYER_GRAVITY * dt;
        }
    }

    private void HandleInput(float dt)
    {
        float inputX = Input.GetAxis("move_left", "move_right");
        float targetSpeed = inputX * GameConstants.PLAYER_MOVE_SPEED;
        float control = IsOnFloor() ? 1.0f : GameConstants.PLAYER_AIR_CONTROL;

        Velocity = new Vector2(Mathf.Lerp(Velocity.X, targetSpeed, dt * 12.0f * control), Velocity.Y);

        if (Input.IsActionJustPressed("jump"))
        {
            _jumpBufferTimer = GameConstants.JUMP_BUFFER_TIME;
        }

        if (_jumpBufferTimer > 0.0f && _coyoteTimer > 0.0f)
        {
            Velocity = new Vector2(Velocity.X, GameConstants.PLAYER_JUMP_FORCE);
            _jumpBufferTimer = 0.0f;
            _coyoteTimer = 0.0f;
        }

        if (Input.IsActionJustPressed("hook_shot"))
        {
            TryAttachHook();
        }

        if (Input.IsActionJustReleased("hook_shot") && _isHooked)
        {
            ReleaseHook();
        }
    }

    private Vector2 MoveAndSlideWithHook(Vector2 currentVelocity, float dt)
    {
        if (!_isHooked)
        {
            return currentVelocity;
        }

        Vector2 toHook = _hookPoint - GlobalPosition;
        if (toHook.Length() > GameConstants.HOOK_MAX_DISTANCE)
        {
            ReleaseHook();
            return currentVelocity;
        }

        Vector2 pullDirection = toHook.Normalized();
        Vector2 hookAcceleration = pullDirection * GameConstants.HOOK_PULL_STRENGTH * dt;
        return currentVelocity + hookAcceleration;
    }

    private void HandleState()
    {
        if (_isHooked)
        {
            _state = PlayerState.HookSwing;
            return;
        }

        if (!IsOnFloor())
        {
            _state = Velocity.Y < 0.0f ? PlayerState.Jump : PlayerState.Fall;
            return;
        }

        _state = Mathf.Abs(Velocity.X) > 10.0f ? PlayerState.Run : PlayerState.Idle;
    }

    private void TryAttachHook()
    {
        _hookRay.ForceRaycastUpdate();
        if (!_hookRay.IsColliding())
        {
            return;
        }

        _hookPoint = _hookRay.GetCollisionPoint();
        _isHooked = true;
        _state = PlayerState.HookShoot;
        EventBus.Instance?.EmitHookAttached(GlobalPosition, _hookPoint);
    }

    private void ReleaseHook()
    {
        _isHooked = false;
        Velocity += Velocity.Normalized() * GameConstants.HOOK_RELEASE_BOOST;
        EventBus.Instance?.EmitHookReleased();
    }
}
