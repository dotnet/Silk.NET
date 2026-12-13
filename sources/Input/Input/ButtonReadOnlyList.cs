using System.Collections;
using System.Runtime.CompilerServices;

namespace Silk.NET.Input;

/// <summary>
/// An implementation of <see cref="IReadOnlyList{T}"/> providing utility APIs for getting a <see cref="Button{T}"/>
/// given a button name <typeparamref name="T"/>, that is optimised for storing <see cref="Button{T}"/>s with the
/// given button name type <typeparamref name="T"/> using the most memory-efficient mechanism available.
/// </summary>
/// <typeparam name="T">
/// The button type (e.g. <see cref="JoystickButton"/>, <see cref="PointerButton"/>, etc).
/// </typeparam>
public readonly record struct ButtonReadOnlyList<T> : IReadOnlyList<Button<T>>
    where T : unmanaged, Enum
{
    private readonly IReadOnlyList<Button<T>> _list;
    private readonly IButtonNameResolver<T>? _resolver;

    /// <summary>
    /// A constructor for an input list that takes in:
    /// </summary>
    /// <param name="buttonList">A list of buttons that will be indexed. If this object also implements
    /// <see cref="IButtonNameResolver{T}"/> then that implementation will be used for name-based lookups.</param>
    public ButtonReadOnlyList(IReadOnlyList<Button<T>> buttonList)
    {
        _resolver = buttonList as IButtonNameResolver<T>;
        _list = buttonList;
    }

    /// <summary>
    /// Gets the state for the button with the given name, or default if not found.
    /// </summary>
    /// <param name="name">The button name.</param>
    public Button<T> this[T name]
    {
        get
        {
            if (_resolver is not null)
            {
                return _resolver.TryResolve(name, out var resolved) ? resolved : default;
            }

            var idx = name.Index();
            if (idx < 0 || idx >= _list.Count)
            {
                return default;
            }

            var button = _list[idx];
            return button.Name.EnumEquals(name) ? button : default;
        }
    }

    /// <inheritdoc />
    /// <remarks>Useful when used with pre-cached index calculations for hot paths</remarks>
    public Button<T> this[int index] => _list[index];

    /// <inheritdoc />
    public IEnumerator<Button<T>> GetEnumerator() => _list.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <inheritdoc />
    public int Count => _list.Count;


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal IReadOnlyList<Button<T>> CreateListCopy() => _list.ToArray();
}
