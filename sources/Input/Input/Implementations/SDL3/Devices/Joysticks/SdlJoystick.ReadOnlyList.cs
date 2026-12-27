// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections;

namespace Silk.NET.Input.SDL3.Devices.Joysticks;

internal sealed partial class SdlJoystick
{
    /// <summary>
    /// The buttons a joystick presents: its own raw buttons by index, and the buttons of the gamepad it is paired
    /// with by name.
    /// </summary>
    private sealed class JoystickButtonReadOnlyList
        : IReadOnlyList<Button<JoystickButton>>,
            IButtonNameResolver<JoystickButton>
    {
        private readonly ButtonState[] _buttonStates;
        private IReadOnlyList<Button<JoystickButton>>? _gamepadButtons;

        public JoystickButtonReadOnlyList(ButtonState[] buttonStates) =>
            _buttonStates = buttonStates;

        /// <summary>
        /// Sets the reference button map
        /// </summary>
        /// <param name="buttons"></param>
        public void PairGamepad(IReadOnlyList<Button<JoystickButton>> buttons)
        {
            if (_gamepadButtons is not null)
            {
                InputLog.Error("Buttons are already paired and are being unexpectedly overridden");
            }

            _gamepadButtons = buttons;
        }

        /// <summary>
        /// Resets the reference button map if it matches the provided buttons
        /// </summary>
        /// <param name="buttons"></param>
        public void UnpairGamepad(IReadOnlyList<Button<JoystickButton>> buttons)
        {
            if (ReferenceEquals(_gamepadButtons, buttons))
            {
                _gamepadButtons = null;
            }
        }

        /// <inheritdoc />
        public int Count => _buttonStates.Length;

        /// <inheritdoc />
        public Button<JoystickButton> this[int index] =>
            index >= 0 && index < _buttonStates.Length ? RawButton(index) : default;

        /// <inheritdoc />
        public IEnumerator<Button<JoystickButton>> GetEnumerator()
        {
            for (var index = 0; index < _buttonStates.Length; index++)
            {
                yield return RawButton(index);
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <summary>
        /// Resolves the given name to the paired gamepad's button, or to the joystick's own raw button for an
        /// unnamed value.
        /// </summary>
        public bool TryResolve(JoystickButton name, out Button<JoystickButton> button)
        {
            if (_gamepadButtons is not null)
            {
                var gamepadIndex = name.Index();
                if (gamepadIndex >= 0 && gamepadIndex < _gamepadButtons.Count)
                {
                    button = _gamepadButtons[gamepadIndex];
                    return true;
                }
            }

            if (name.IsIdentified())
            {
                // identified buttons are not possible without a gamepad mapping
                button = default;
                return false;
            }

            var rawIndex = (int)name;
            if (rawIndex >= 0 && rawIndex < _buttonStates.Length)
            {
                button = RawButton(rawIndex);
                return true;
            }

            button = default;
            return false;
        }

        /// <summary>
        /// Gets the joystick's own button at the given raw index, presented under its unnamed value.
        /// </summary>
        private Button<JoystickButton> RawButton(int buttonIndex)
        {
            ref readonly var state = ref _buttonStates[buttonIndex];
            return new Button<JoystickButton>(
                (JoystickButton)buttonIndex,
                state.IsDown,
                state.Pressure
            );
        }
    }
}
