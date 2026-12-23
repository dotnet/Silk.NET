using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace Silk.NET.Input;

/// <summary>
/// Contains information pertaining to a <see cref="TargetPoint"/> change on a <see cref="IPointerDevice"/>,
/// </summary>
public readonly record struct PointChangedEvent
{
    /// <summary>Initializes a new instance of the <see cref="PointChangedEvent"/> struct.</summary>
    /// <param name="pointer"><inheritdoc cref="Pointer" path="/summary/node()"/></param>
    /// <param name="timestamp"><inheritdoc cref="Timestamp" path="/summary/node()"/></param>
    /// <param name="oldPoint"><inheritdoc cref="OldPoint" path="/summary/node()"/></param>
    /// <param name="newPoint"><inheritdoc cref="NewPoint" path="/summary/node()"/></param>
    public PointChangedEvent(
        IPointerDevice pointer,
        long timestamp,
        TargetPoint? oldPoint,
        TargetPoint? newPoint
    )
    {
        Pointer = pointer;
        Timestamp = timestamp;
        OldPoint = oldPoint;
        NewPoint = newPoint;

        if (oldPoint is not { } oldPt || newPoint is not { } newPt || newPt.Target != oldPt.Target)
        {
            Delta = Vector3.Zero;
        }
        else
        {
            Delta = newPt.Position - oldPt.Position;
        }
    }

    /// <summary>The pointer device with which the user is pointing.</summary>
    public readonly IPointerDevice Pointer;

    /// <summary>
    /// The timestamp (as retrieved from <see cref="Stopwatch.GetTimestamp"/>) at which the event occurred.
    /// </summary>
    public readonly long Timestamp;

    /// <summary>
    /// The previous state for this <see cref="TargetPoint"/>. If this is a new point (e.g. a finger has only just touched a
    /// touch screen), this shall be <c>null</c>.
    /// </summary>
    public readonly TargetPoint? OldPoint;

    /// <summary>
    /// The new state for this <see cref="TargetPoint"/>. If the point is no longer valid (e.g. a finger is no longer
    /// touching a touch screen), this shall be <c>null</c>.
    /// </summary>
    public readonly TargetPoint? NewPoint;

    /// <summary>
    /// The difference between the old and new points in target space.
    /// Zero when either point is <c>null</c> or when either points' <see cref="TargetPoint.Position"/> is based on
    /// different target spaces.
    /// </summary>
    public readonly Vector3 Delta;
}
