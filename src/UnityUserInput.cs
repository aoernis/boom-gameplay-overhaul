//
// Copyright (C) 1993-1996 Id Software, Inc.
// Copyright (C) 2019-2020 Nobuaki Tanaka
//
// This program is free software; you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation; either version 2 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//



// Derived from managed-doom's SilkUserInput.cs, adapted to Unity's Input System.

using System;
using ManagedDoom;
using ManagedDoom.UserInput;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using EventType = ManagedDoom.EventType;

namespace Aoernis.Boom
{
    internal sealed class UnityUserInput : IUserInput
    {
        // Same correction as the game's own MouseController: macOS reports much smaller deltas.
        private static readonly float MouseDeltaMultiplier =
            Application.platform == RuntimePlatform.OSXPlayer ? 7.5f : 1f;

        // Input System keys are physical positions, so WASD is ZQSD on an AZERTY keyboard.
        private static readonly (DoomKey Doom, Key Unity)[] KeyMap =
        {
            (DoomKey.A, Key.A),
            (DoomKey.B, Key.B),
            (DoomKey.C, Key.C),
            (DoomKey.D, Key.D),
            (DoomKey.E, Key.E),
            (DoomKey.F, Key.F),
            (DoomKey.G, Key.G),
            (DoomKey.H, Key.H),
            (DoomKey.I, Key.I),
            (DoomKey.J, Key.J),
            (DoomKey.K, Key.K),
            (DoomKey.L, Key.L),
            (DoomKey.M, Key.M),
            (DoomKey.N, Key.N),
            (DoomKey.O, Key.O),
            (DoomKey.P, Key.P),
            (DoomKey.Q, Key.Q),
            (DoomKey.R, Key.R),
            (DoomKey.S, Key.S),
            (DoomKey.T, Key.T),
            (DoomKey.U, Key.U),
            (DoomKey.V, Key.V),
            (DoomKey.W, Key.W),
            (DoomKey.X, Key.X),
            (DoomKey.Y, Key.Y),
            (DoomKey.Z, Key.Z),
            (DoomKey.Escape, Key.Escape),
            (DoomKey.Comma, Key.Comma),
            (DoomKey.Period, Key.Period),
            (DoomKey.Slash, Key.Slash),
            (DoomKey.Semicolon, Key.Semicolon),
            (DoomKey.Backslash, Key.Backslash),
            (DoomKey.Space, Key.Space),
            (DoomKey.Enter, Key.Enter),
            (DoomKey.Backspace, Key.Backspace),
            (DoomKey.Tab, Key.Tab),
            (DoomKey.PageUp, Key.PageUp),
            (DoomKey.PageDown, Key.PageDown),
            (DoomKey.End, Key.End),
            (DoomKey.Home, Key.Home),
            (DoomKey.Insert, Key.Insert),
            (DoomKey.Delete, Key.Delete),
            (DoomKey.Pause, Key.Pause),
            (DoomKey.F1, Key.F1),
            (DoomKey.F2, Key.F2),
            (DoomKey.F3, Key.F3),
            (DoomKey.F4, Key.F4),
            (DoomKey.F5, Key.F5),
            (DoomKey.F6, Key.F6),
            (DoomKey.F7, Key.F7),
            (DoomKey.F8, Key.F8),
            (DoomKey.F9, Key.F9),
            (DoomKey.F10, Key.F10),
            (DoomKey.F11, Key.F11),
            (DoomKey.F12, Key.F12),
            (DoomKey.Num0, Key.Digit0),
            (DoomKey.Num1, Key.Digit1),
            (DoomKey.Num2, Key.Digit2),
            (DoomKey.Num3, Key.Digit3),
            (DoomKey.Num4, Key.Digit4),
            (DoomKey.Num5, Key.Digit5),
            (DoomKey.Num6, Key.Digit6),
            (DoomKey.Num7, Key.Digit7),
            (DoomKey.Num8, Key.Digit8),
            (DoomKey.Num9, Key.Digit9),
            (DoomKey.Numpad0, Key.Numpad0),
            (DoomKey.Numpad1, Key.Numpad1),
            (DoomKey.Numpad2, Key.Numpad2),
            (DoomKey.Numpad3, Key.Numpad3),
            (DoomKey.Numpad4, Key.Numpad4),
            (DoomKey.Numpad5, Key.Numpad5),
            (DoomKey.Numpad6, Key.Numpad6),
            (DoomKey.Numpad7, Key.Numpad7),
            (DoomKey.Numpad8, Key.Numpad8),
            (DoomKey.Numpad9, Key.Numpad9),
            (DoomKey.LControl, Key.LeftCtrl),
            (DoomKey.RControl, Key.RightCtrl),
            (DoomKey.LShift, Key.LeftShift),
            (DoomKey.RShift, Key.RightShift),
            (DoomKey.LAlt, Key.LeftAlt),
            (DoomKey.RAlt, Key.RightAlt),
            (DoomKey.LBracket, Key.LeftBracket),
            (DoomKey.RBracket, Key.RightBracket),
            (DoomKey.Equal, Key.Equals),
            (DoomKey.Subtract, Key.Minus),
            (DoomKey.Quote, Key.Quote),
            (DoomKey.Left, Key.LeftArrow),
            (DoomKey.Right, Key.RightArrow),
            (DoomKey.Up, Key.UpArrow),
            (DoomKey.Down, Key.DownArrow),
            (DoomKey.Add, Key.NumpadPlus),
            (DoomKey.Subtract, Key.NumpadMinus),
            (DoomKey.Multiply, Key.NumpadMultiply),
            (DoomKey.Divide, Key.NumpadDivide),
            (DoomKey.Enter, Key.NumpadEnter),
        };

        private readonly Config config;
        private int turnHeld;
        private bool mouseGrabbed;
        private Vector2 mouseDelta;

        public UnityUserInput(Config config)
        {
            this.config = config;
        }

        /// <summary>Called every Unity frame: the engine itself only ticks at 35 Hz.</summary>
        public void Poll(ManagedDoom.Doom doom)
        {
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                foreach (var (doomKey, unityKey) in KeyMap)
                {
                    var control = keyboard[unityKey];
                    if (control.wasPressedThisFrame)
                    {
                        doom.PostEvent(new DoomEvent(EventType.KeyDown, doomKey));
                    }
                    if (control.wasReleasedThisFrame)
                    {
                        doom.PostEvent(new DoomEvent(EventType.KeyUp, doomKey));
                    }
                }
            }

            if (mouseGrabbed && Mouse.current != null)
            {
                mouseDelta += Mouse.current.delta.ReadValue() * MouseDeltaMultiplier;
            }
        }

        public void BuildTicCmd(TicCmd cmd)
        {
            var keyForward = IsPressed(config.key_forward);
            var keyBackward = IsPressed(config.key_backward);
            var keyStrafeLeft = IsPressed(config.key_strafeleft);
            var keyStrafeRight = IsPressed(config.key_straferight);
            var keyTurnLeft = IsPressed(config.key_turnleft);
            var keyTurnRight = IsPressed(config.key_turnright);
            var keyFire = IsPressed(config.key_fire);
            var keyUse = IsPressed(config.key_use);
            var keyRun = IsPressed(config.key_run);
            var keyStrafe = IsPressed(config.key_strafe);

            cmd.Clear();

            var strafe = keyStrafe;
            var speed = keyRun ? 1 : 0;
            var forward = 0;
            var side = 0;

            if (config.game_alwaysrun)
            {
                speed = 1 - speed;
            }

            if (keyTurnLeft || keyTurnRight)
            {
                turnHeld++;
            }
            else
            {
                turnHeld = 0;
            }

            int turnSpeed;
            if (turnHeld < PlayerBehavior.SlowTurnTics)
            {
                turnSpeed = 2;
            }
            else
            {
                turnSpeed = speed;
            }

            if (strafe)
            {
                if (keyTurnRight)
                {
                    side += PlayerBehavior.SideMove[speed];
                }
                if (keyTurnLeft)
                {
                    side -= PlayerBehavior.SideMove[speed];
                }
            }
            else
            {
                if (keyTurnRight)
                {
                    cmd.AngleTurn -= (short)PlayerBehavior.AngleTurn[turnSpeed];
                }
                if (keyTurnLeft)
                {
                    cmd.AngleTurn += (short)PlayerBehavior.AngleTurn[turnSpeed];
                }
            }

            if (keyForward)
            {
                forward += PlayerBehavior.ForwardMove[speed];
            }
            if (keyBackward)
            {
                forward -= PlayerBehavior.ForwardMove[speed];
            }

            if (keyStrafeLeft)
            {
                side -= PlayerBehavior.SideMove[speed];
            }
            if (keyStrafeRight)
            {
                side += PlayerBehavior.SideMove[speed];
            }

            if (keyFire)
            {
                cmd.Buttons |= TicCmdButtons.Attack;
            }

            if (keyUse)
            {
                cmd.Buttons |= TicCmdButtons.Use;
            }

            for (var i = 0; i < 7; i++)
            {
                if (IsPressed(DoomKey.Num1 + i))
                {
                    cmd.Buttons |= TicCmdButtons.Change;
                    cmd.Buttons |= (byte)(i << TicCmdButtons.WeaponShift);
                    break;
                }
            }

            var ms = 0.5F * config.mouse_sensitivity;
            var mx = (int)MathF.Round(ms * mouseDelta.x);
            var my = config.mouse_disableyaxis ? 0 : (int)MathF.Round(ms * mouseDelta.y);
            mouseDelta = Vector2.zero;
            forward += my;
            if (strafe)
            {
                side += mx * 2;
            }
            else
            {
                cmd.AngleTurn -= (short)(mx * 0x8);
            }

            cmd.ForwardMove += (sbyte)Math.Clamp(forward, -PlayerBehavior.MaxMove, PlayerBehavior.MaxMove);
            cmd.SideMove += (sbyte)Math.Clamp(side, -PlayerBehavior.MaxMove, PlayerBehavior.MaxMove);
        }

        private bool IsPressed(KeyBinding binding)
        {
            foreach (var key in binding.Keys)
            {
                if (IsPressed(key))
                {
                    return true;
                }
            }

            if (mouseGrabbed && Mouse.current != null)
            {
                foreach (var button in binding.MouseButtons)
                {
                    var control = GetMouseButton(button);
                    if (control != null && control.isPressed)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool IsPressed(DoomKey key)
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return false;
            }
            foreach (var (doomKey, unityKey) in KeyMap)
            {
                if (doomKey == key && keyboard[unityKey].isPressed)
                {
                    return true;
                }
            }
            return false;
        }

        private static ButtonControl GetMouseButton(DoomMouseButton button)
        {
            switch (button)
            {
                case DoomMouseButton.Mouse1: return Mouse.current.leftButton;
                case DoomMouseButton.Mouse2: return Mouse.current.rightButton;
                case DoomMouseButton.Mouse3: return Mouse.current.middleButton;
                case DoomMouseButton.Mouse4: return Mouse.current.backButton;
                case DoomMouseButton.Mouse5: return Mouse.current.forwardButton;
                default: return null;
            }
        }

        public void Reset() => mouseDelta = Vector2.zero;

        public void GrabMouse()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            mouseGrabbed = true;
            mouseDelta = Vector2.zero;
        }

        public void ReleaseMouse()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            mouseGrabbed = false;
        }

        public int MaxMouseSensitivity => 15;

        public int MouseSensitivity
        {
            get => config.mouse_sensitivity;
            set => config.mouse_sensitivity = value;
        }
    }
}
