using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Switch;

namespace SuperBella
{
    // Face buttons keep their physical positions across controllers.
    public sealed class PadLabels
    {
        public static readonly PadLabels Xbox = new("A", "X", "B", "Y", "MENU", "LB");
        public static readonly PadLabels PlayStation = new("CROSS", "SQUARE", "CIRCLE", "TRIANGLE", "OPTIONS", "L1");
        public static readonly PadLabels Switch = new("B", "Y", "A", "X", "PLUS", "L");
        public readonly string confirm, punch, caption, paused, shortcuts, results;

        PadLabels(string south, string west, string east, string north, string menu, string sound)
        {
            confirm = south;
            punch = west;
            caption = $"STICK / D-PAD   MOVE       {south}   JUMP & GLIDE       {west}   PUNCH       {menu}   PAUSE       {sound}   SOUND";
            paused = $"MOVE   STICK / D-PAD       JUMP   {south}       PUNCH   {west}";
            results = $"{south}   SELECT        {east}   TITLE        {sound}   SOUND";
            shortcuts = $"{results}        {north}   RESTART";
        }

        public static PadLabels For(Gamepad pad) => pad switch
        {
            null => null,
            DualShockGamepad => PlayStation,
            SwitchProController => Switch,
            _ => Xbox
        };

        public string Hint(string text) => text.Replace("{jump}", confirm).Replace("{punch}", punch);
    }

    public sealed class PilotControls
    {
        public Gamepad Active { get; private set; }
        public PadLabels Labels => PadLabels.For(Active);
        public bool Disconnected { get; private set; }
        public bool Pause, Restart, Home, Confirm, Mute;
        public Command Action;
        public Vector2Int Navigate { get; private set; }
        Vector2Int lastDirection;

        public void Connect(Gamepad pad)
        {
            Active = pad;
            Disconnected = false;
            lastDirection = Vector2Int.zero;
        }

        public bool Lost(Gamepad pad)
        {
            if (pad != Active) return false;
            Connect(null);
            Disconnected = true;
            return true;
        }

        static bool Used(Gamepad p) =>
            p.buttonSouth.wasPressedThisFrame || p.buttonWest.wasPressedThisFrame ||
            p.buttonEast.wasPressedThisFrame || p.buttonNorth.wasPressedThisFrame ||
            p.startButton.wasPressedThisFrame || p.leftShoulder.wasPressedThisFrame ||
            p.leftStick.IsActuated(.22f) || p.dpad.IsActuated();

        // The stick has Unity's radial dead zone already. Rescale the horizontal
        // component so a diagonal tilt can still reach full running speed.
        static float RunAxis(Vector2 dpad, Vector2 stick)
        {
            if (dpad.x != 0) return Mathf.Sign(dpad.x);
            return Mathf.Sign(stick.x) * Mathf.InverseLerp(.15f, .7f, Mathf.Abs(stick.x));
        }

        // A held input produces only one menu step, including across a pause.
        Vector2Int MenuStep(Vector2 axis)
        {
            float x = Mathf.Abs(axis.x), y = Mathf.Abs(axis.y);
            if (Mathf.Max(x, y) < .28f) lastDirection = Vector2Int.zero;
            if (Mathf.Max(x, y) < .55f) return Vector2Int.zero;
            var dir = x > y ? new Vector2Int((int)Mathf.Sign(axis.x), 0)
                            : new Vector2Int(0, (int)Mathf.Sign(axis.y));
            if (dir == lastDirection) return Vector2Int.zero;
            lastDirection = dir;
            return dir;
        }

        public void Read()
        {
            var k = Keyboard.current;
            bool keyboard = k != null && k.anyKey.wasPressedThisFrame;
            if (keyboard) Connect(null);
            else
            {
                // Ignore incidental device events such as gyro updates on an idle second pad.
                foreach (var pad in Gamepad.all)
                    if (pad.enabled && pad != Active && Used(pad)) { Connect(pad); break; }
            }

            var p = Active;
            Vector2 dpad = p?.dpad.ReadValue() ?? Vector2.zero;
            Vector2 stick = p?.leftStick.ReadValue() ?? Vector2.zero;
            Navigate = MenuStep(dpad != Vector2.zero ? dpad : stick);
            float move = 0;
            if (k != null)
            {
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) --move;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) ++move;
            }
            Action = new Command
            {
                move = move == 0 ? RunAxis(dpad, stick) : move,
                jump = k?.spaceKey.wasPressedThisFrame == true || p?.buttonSouth.wasPressedThisFrame == true,
                held = k?.spaceKey.isPressed == true || p?.buttonSouth.isPressed == true,
                punch = k?.xKey.wasPressedThisFrame == true || p?.buttonWest.wasPressedThisFrame == true
            };
            Pause = k?.escapeKey.wasPressedThisFrame == true || p?.startButton.wasPressedThisFrame == true;
            Confirm = Action.jump || k?.enterKey.wasPressedThisFrame == true;
            Restart = k?.rKey.wasPressedThisFrame == true || p?.buttonNorth.wasPressedThisFrame == true;
            Home = k?.tKey.wasPressedThisFrame == true || p?.buttonEast.wasPressedThisFrame == true;
            Mute = k?.mKey.wasPressedThisFrame == true || p?.leftShoulder.wasPressedThisFrame == true;
        }
    }
}
