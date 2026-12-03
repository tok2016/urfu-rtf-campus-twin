using System;

public abstract class Command
{
    public Action Executed;
    public Action Undone;
    public Action Deleted;

    public virtual void Execute()
    {
        Executed?.Invoke();
    }

    public virtual void Undo()
    {
        Undone?.Invoke();
    }

    public virtual void OnDelete()
    {
        Deleted?.Invoke();
        ClearActions();
    }

    protected void ClearActions()
    {
        Executed = null;
        Undone = null;
        Deleted = null;
    }
}
