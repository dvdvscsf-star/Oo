using Godot;

namespace SanabiClone.Core;

public static class GameConstants
{
    public const float PLAYER_GRAVITY = 2800.0f;
    public const float PLAYER_JUMP_FORCE = -900.0f;
    public const float PLAYER_MOVE_SPEED = 420.0f;
    public const float PLAYER_AIR_CONTROL = 0.8f;

    public const float COYOTE_TIME = 0.12f;
    public const float JUMP_BUFFER_TIME = 0.12f;

    public const float HOOK_MAX_DISTANCE = 700.0f;
    public const float HOOK_PULL_STRENGTH = 2100.0f;
    public const float HOOK_RELEASE_BOOST = 320.0f;

    public const float ENEMY_PATROL_SPEED = 140.0f;
    public const float ENEMY_CHASE_SPEED = 220.0f;
    public const float ENEMY_ATTACK_RANGE = 90.0f;

    public const float CHECKPOINT_INTERVAL_SECONDS = 30.0f;
    public const float HOOK_POINT_REACH_SECONDS = 4.0f;
}
