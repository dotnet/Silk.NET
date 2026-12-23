using System.Numerics;

namespace Silk.NET.Input;

/// <summary>
/// Contains user input received from an <see cref="IMouse"/>.
/// </summary>
public sealed class MouseState(
    ButtonReadOnlyList<PointerButton> buttons,
    InputReadOnlyList<TargetPoint> points,
    Vector2 wheelPosition,
    float gripPressure = 0
) : PointerState(buttons, points, gripPressure)
{
    /// <summary>
    /// Gets the current position of the scroll wheel in number of ratchets
    /// between the previous and latest times the input was captured by the backend
    /// </summary>
    public Vector2 WheelPosition { get; internal set; } = wheelPosition;
}
