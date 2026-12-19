using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace Silk.NET.Input;

/// <summary>
/// Contains information pertaining to a <see cref="TargetPoint"/> change on a <see cref="IPointerDevice"/>,
/// </summary>
/// <param name="Pointer">The pointer device with which the user is pointing.</param>
/// <param name="Timestamp">
/// The timestamp (as retrieved from <see cref="Stopwatch.GetTimestamp"/>) at which the event occurred.
/// </param>
/// <param name="OldPoint">
/// The previous state for this <see cref="TargetPoint"/>. If this is a new point (e.g. a finger has only just touched a
/// touch screen), this shall be <c>null</c>.
/// </param>
/// <param name="NewPoint">
/// The new state for this <see cref="TargetPoint"/>. If the point is no longer valid (e.g. a finger is no longer
/// touching a touch screen), this shall be <c>null</c>.
/// </param>
public readonly record struct PointChangedEvent(
    IPointerDevice Pointer,
    long Timestamp,
    TargetPoint? OldPoint,
    TargetPoint? NewPoint
);

/// <summary>
/// A hypothetical set of extension methods for <seealso cref="PointChangedEvent"/>s.
/// </summary>
/// <remarks>
/// This extension set has no API/ABI stability guarantees, as it is not defined by the input spec.
/// </remarks>
[Experimental(
    "ST0006",
    UrlFormat = "https://dotnet.github.io/Silk.NET/docs/v3/silk.net/diagnostics/{0}"
)]
public static class PointChangedEventExtensions
{
    extension(PointChangedEvent evt)
    {
        /// <summary>
        /// Returns the change in position for this event.
        /// </summary>
        public Vector3 Delta
        {
            get
            {
                if (evt.OldPoint is not { } oldPt || evt.NewPoint is not { } newPt)
                {
                    return Vector3.Zero;
                }

                return newPt.Position - oldPt.Position;
            }
        }
    }
}
