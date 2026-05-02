using System;
using Godot;

namespace SanabiClone.Core;

public partial class EventBus : Node
{
    public static EventBus Instance { get; private set; }

    public event Action<Vector2, Vector2>? HookAttached;
    public event Action? HookReleased;
    public event Action<Node2D>? EnemyTelegraphStarted;
    public event Action<Node2D>? EnemyAttackExecuted;

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _ExitTree()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void EmitHookAttached(Vector2 playerPosition, Vector2 hookPoint) => HookAttached?.Invoke(playerPosition, hookPoint);
    public void EmitHookReleased() => HookReleased?.Invoke();
    public void EmitEnemyTelegraphStarted(Node2D enemy) => EnemyTelegraphStarted?.Invoke(enemy);
    public void EmitEnemyAttackExecuted(Node2D enemy) => EnemyAttackExecuted?.Invoke(enemy);
}
