using System;

/// <summary>
/// Базовый класс для команд. Команда управляет действием, которое можно отменить и вернуть.
/// </summary>
public abstract class Command
{
    public event Action Executed;
    public event Action Undone;
    public event Action Deleted;

    /// <summary>
    /// Выполняет действие.
    /// </summary>
    public virtual void Execute()
    {
        Executed?.Invoke();
    }

    /// <summary>
    /// Отменяет действие.
    /// </summary>
    public virtual void Undo()
    {
        Undone?.Invoke();
    }

    /// <summary>
    /// Выполняет действия при удалении команды.
    /// </summary>
    public virtual void OnDelete()
    {
        Deleted?.Invoke();
        ClearActions();
    }

    /// <summary>
    /// Очищает все события.
    /// </summary>
    protected void ClearActions()
    {
        Executed = null;
        Undone = null;
        Deleted = null;
    }
}
