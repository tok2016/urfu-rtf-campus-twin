using UnityEngine;

/// <summary>
/// Поведение для внутреннего меню в контекстном меню.
/// </summary>
public interface IContextSubmenu
{
    /// <summary>
    /// Выполняет действия при открытии контекстного меню.
    /// </summary>
    /// <param name="mousePosition">Позиция мыши на экране в момент открытия.</param>
    public void OnOpen(Vector2 mousePosition);

    /// <summary>
    /// Выполняет действия при закрытии контекстного меню.
    /// </summary>
    /// <param name="mousePosition">Позиция мыши на экране в момент закрытия.</param>
    public void OnClose(Vector2 mousePosition);
}
