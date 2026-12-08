using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace KeyboardSorcery
{
    internal enum MouseBinding
    {
        None,
        LeftMouse,
        RightMouse,
        MiddleMouse
    }

    [Serializable]
    internal class BindingConfig
    {
        public string MoveForward = "W";
        public string MoveBackward = "S";
        public string MoveLeft = "A";
        public string MoveRight = "D";
        public string TurnLeft = "Q";
        public string TurnRight = "E";

        public string Jump = "F";
        public string Kick = "G";
        public string Crouch = "LeftCtrl";
        public string Sprint = "LeftShift";
        public string HandRotateModifier = "LeftShift";
        public string Menu = "Tab";
        public string ReloadBindings = "F10";
        public string ToggleCursor = "H";
        public string ChainModifier = "LeftAlt";

        public string LeftTrigger = "Digit1";
        public string RightTrigger = "Digit2";
        public string LeftGrip = "Digit3";
        public string RightGrip = "Digit4";

        public string LeftPrimary = "Z";
        public string RightPrimary = "C";
        public string LeftSecondary = "X";
        public string RightSecondary = "V";

        public string LeftHandButton = "LeftMouse";
        public string RightHandButton = "RightMouse";
    }

    /// <summary>
    /// Loads bindings.json from the mod folder when present, otherwise from the
    /// game's persistent data folder. Invalid values fall back to defaults.
    /// </summary>
    internal static class Bindings
    {
        private static readonly BindingConfig Defaults = new BindingConfig();
        private static string modFolderRoot;

        public static BindingConfig Config { get; private set; } = new BindingConfig();

        public static string UserConfigPath =>
            Path.Combine(Application.persistentDataPath, "KeyboardSorcery", "bindings.json");

        public static string ConfigPath { get; private set; } = string.Empty;

        public static Key MoveForward { get; private set; }
        public static Key MoveBackward { get; private set; }
        public static Key MoveLeft { get; private set; }
        public static Key MoveRight { get; private set; }
        public static Key TurnLeft { get; private set; }
        public static Key TurnRight { get; private set; }

        public static Key Jump { get; private set; }
        public static Key Kick { get; private set; }
        public static Key Crouch { get; private set; }
        public static Key Sprint { get; private set; }
        public static Key HandRotateModifier { get; private set; }
        public static Key Menu { get; private set; }
        public static Key Reload { get; private set; }
        public static Key ToggleCursor { get; private set; }
        public static Key ChainModifier { get; private set; }

        public static Key LeftTrigger { get; private set; }
        public static Key RightTrigger { get; private set; }
        public static Key LeftGrip { get; private set; }
        public static Key RightGrip { get; private set; }

        public static Key LeftPrimary { get; private set; }
        public static Key RightPrimary { get; private set; }
        public static Key LeftSecondary { get; private set; }
        public static Key RightSecondary { get; private set; }

        public static MouseBinding LeftHandButton { get; private set; }
        public static MouseBinding RightHandButton { get; private set; }

        public static void Load(string modFolderPath = null)
        {
            if (!string.IsNullOrEmpty(modFolderPath))
            {
                modFolderRoot = modFolderPath;
            }

            BindingConfig defaults = new BindingConfig();
            string modConfig = GetModFolderConfigPath();
            string userConfig = UserConfigPath;
            string path = !string.IsNullOrEmpty(modConfig) && File.Exists(modConfig)
                ? modConfig
                : userConfig;
            ConfigPath = path;

            try
            {
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    Config = JsonConvert.DeserializeObject<BindingConfig>(json) ?? defaults;
                    string source = path == modConfig ? "mod folder" : "user data";
                    KSLog.Info("[KeyboardSorcery] Loaded bindings from " + source + ": " + path);
                }
                else
                {
                    Config = defaults;
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(path, JsonConvert.SerializeObject(Config, Formatting.Indented));
                    KSLog.Info("[KeyboardSorcery] Wrote default bindings to " + path);
                }
            }
            catch (Exception ex)
            {
                Config = defaults;
                KSLog.Error("[KeyboardSorcery] Could not load bindings.json (" + path + "); using defaults. " + ex);
            }

            Apply();
        }

        private static string GetModFolderConfigPath()
        {
            return string.IsNullOrEmpty(modFolderRoot)
                ? null
                : Path.Combine(modFolderRoot, "bindings.json");
        }

        private static void Apply()
        {
            MoveForward = ParseKey(Config.MoveForward, DefaultKey(Defaults.MoveForward));
            MoveBackward = ParseKey(Config.MoveBackward, DefaultKey(Defaults.MoveBackward));
            MoveLeft = ParseKey(Config.MoveLeft, DefaultKey(Defaults.MoveLeft));
            MoveRight = ParseKey(Config.MoveRight, DefaultKey(Defaults.MoveRight));
            TurnLeft = ParseKey(Config.TurnLeft, DefaultKey(Defaults.TurnLeft));
            TurnRight = ParseKey(Config.TurnRight, DefaultKey(Defaults.TurnRight));

            Jump = ParseKey(Config.Jump, DefaultKey(Defaults.Jump));
            Kick = ParseKey(Config.Kick, DefaultKey(Defaults.Kick));
            Crouch = ParseKey(Config.Crouch, DefaultKey(Defaults.Crouch));
            Sprint = ParseKey(Config.Sprint, DefaultKey(Defaults.Sprint));
            HandRotateModifier = ParseKey(Config.HandRotateModifier, DefaultKey(Defaults.HandRotateModifier));
            Menu = ParseKey(Config.Menu, DefaultKey(Defaults.Menu));
            Reload = ParseKey(Config.ReloadBindings, DefaultKey(Defaults.ReloadBindings));
            ToggleCursor = ParseKey(Config.ToggleCursor, DefaultKey(Defaults.ToggleCursor));
            ChainModifier = ParseKey(Config.ChainModifier, DefaultKey(Defaults.ChainModifier));

            LeftTrigger = ParseKey(Config.LeftTrigger, DefaultKey(Defaults.LeftTrigger));
            RightTrigger = ParseKey(Config.RightTrigger, DefaultKey(Defaults.RightTrigger));
            LeftGrip = ParseKey(Config.LeftGrip, DefaultKey(Defaults.LeftGrip));
            RightGrip = ParseKey(Config.RightGrip, DefaultKey(Defaults.RightGrip));

            LeftPrimary = ParseKey(Config.LeftPrimary, DefaultKey(Defaults.LeftPrimary));
            RightPrimary = ParseKey(Config.RightPrimary, DefaultKey(Defaults.RightPrimary));
            LeftSecondary = ParseKey(Config.LeftSecondary, DefaultKey(Defaults.LeftSecondary));
            RightSecondary = ParseKey(Config.RightSecondary, DefaultKey(Defaults.RightSecondary));

            LeftHandButton = ParseMouse(Config.LeftHandButton, DefaultMouse(Defaults.LeftHandButton));
            RightHandButton = ParseMouse(Config.RightHandButton, DefaultMouse(Defaults.RightHandButton));

            if (Jump == Key.Space)
            {
                KSLog.Warn("[KeyboardSorcery] Jump is bound to Space, which the game's Spectator component uses to toggle pause. Rebind Jump in bindings.json to avoid the camera/pause conflict.");
            }
        }

        public static bool IsPressed(Key key)
        {
            if (key == Key.None || Keyboard.current == null)
            {
                return false;
            }
            KeyControl control = Keyboard.current[key];
            return control != null && control.isPressed;
        }

        public static bool WasPressed(Key key)
        {
            if (key == Key.None || Keyboard.current == null)
            {
                return false;
            }
            KeyControl control = Keyboard.current[key];
            return control != null && control.wasPressedThisFrame;
        }

        public static bool WasReleased(Key key)
        {
            if (key == Key.None || Keyboard.current == null)
            {
                return false;
            }
            KeyControl control = Keyboard.current[key];
            return control != null && control.wasReleasedThisFrame;
        }

        public static bool IsMousePressed(MouseBinding binding)
        {
            if (Mouse.current == null)
            {
                return false;
            }
            switch (binding)
            {
                case MouseBinding.LeftMouse:
                    return Mouse.current.leftButton.isPressed;
                case MouseBinding.RightMouse:
                    return Mouse.current.rightButton.isPressed;
                case MouseBinding.MiddleMouse:
                    return Mouse.current.middleButton.isPressed;
                default:
                    return false;
            }
        }

        private static Key ParseKey(string raw, Key fallback)
        {
            string name = NormalizeKeyName(raw);
            if (!string.IsNullOrEmpty(name) && Enum.TryParse(name, true, out Key parsed))
            {
                return parsed;
            }

            if (!string.IsNullOrWhiteSpace(raw))
            {
                KSLog.Warn("[KeyboardSorcery] Unknown key '" + raw + "' for binding; using " + fallback);
            }
            return fallback;
        }

        private static MouseBinding ParseMouse(string raw, MouseBinding fallback)
        {
            string name = (raw ?? string.Empty).Replace(" ", string.Empty).ToLowerInvariant();
            switch (name)
            {
                case "leftmouse":
                case "mouseleft":
                case "left":
                case "lmb":
                    return MouseBinding.LeftMouse;
                case "rightmouse":
                case "mouseright":
                case "right":
                case "rmb":
                    return MouseBinding.RightMouse;
                case "middlemouse":
                case "mousemiddle":
                case "middle":
                case "mmb":
                    return MouseBinding.MiddleMouse;
                case "none":
                case "":
                    return MouseBinding.None;
                default:
                    KSLog.Warn("[KeyboardSorcery] Unknown mouse binding '" + raw + "'; using " + fallback);
                    return fallback;
            }
        }

        private static Key DefaultKey(string value)
        {
            string name = NormalizeKeyName(value);
            if (!string.IsNullOrEmpty(name) && Enum.TryParse(name, true, out Key parsed))
            {
                return parsed;
            }

            KSLog.Warn("[KeyboardSorcery] Invalid default key: " + value);
            return Key.None;
        }

        private static MouseBinding DefaultMouse(string value)
        {
            return ParseMouse(value, MouseBinding.None);
        }

        private static string NormalizeKeyName(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return null;
            }

            string name = raw.Trim().Replace(" ", string.Empty);
            if (name.Length == 1 && char.IsDigit(name[0]))
            {
                return "Digit" + name;
            }

            switch (name.ToLowerInvariant())
            {
                case "ctrl":
                    return "LeftCtrl";
                case "shift":
                    return "LeftShift";
                case "alt":
                    return "LeftAlt";
                case "esc":
                    return "Escape";
                case "return":
                    return "Enter";
                case "spacebar":
                    return "Space";
                default:
                    return name;
            }
        }
    }
}
