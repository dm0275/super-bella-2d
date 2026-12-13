using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.XInput;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using static UnityEngine.InputSystem.LowLevel.GamepadButton;

namespace SuperBella.Tests
{
    public class ControllerTests
    {
        Pilot game;
        Gamepad pad;
        int fps;
        const string Record = "Best.sunbell-01";
        float savedBest;
        int savedMute;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            fps = Time.captureFramerate;
            Time.captureFramerate = 60;
            savedBest = PlayerPrefs.GetFloat(Record, -1);
            savedMute = PlayerPrefs.GetInt("Quiet", -1);
            pad = InputSystem.AddDevice<XInputController>();
            yield return SceneManager.LoadSceneAsync("SunbellFalls");
            yield return null;
            game = Object.FindAnyObjectByType<Pilot>();
            Assert.AreEqual(Mode.Title, game.State);
        }

        [TearDown]
        public void CleanUp()
        {
            Time.captureFramerate = fps;
            if (pad.added) InputSystem.RemoveDevice(pad);
            if (savedBest < 0) PlayerPrefs.DeleteKey(Record);
            else PlayerPrefs.SetFloat(Record, savedBest);
            if (savedMute < 0) PlayerPrefs.DeleteKey("Quiet");
            else PlayerPrefs.SetInt("Quiet", savedMute);
            PlayerPrefs.Save();
        }

        IEnumerator Press(GamepadButton button)
        {
            InputSystem.QueueStateEvent(pad, new GamepadState(button));
            yield return null;
            InputSystem.QueueStateEvent(pad, new GamepadState());
            yield return null;
        }

        static bool Visible(string fragment)
        {
            foreach (var label in Object.FindObjectsByType<Text>())
                if (label.isActiveAndEnabled && label.text.Contains(fragment)) return true;
            return false;
        }

        [UnityTest]
        public IEnumerator MenusDisconnectAndReconnect()
        {
            Assert.IsTrue(Visible("LB   SOUND"));
            bool muted = game.Muted;
            yield return Press(DpadUp);
            yield return Press(South);
            Assert.AreNotEqual(muted, game.Muted);
            yield return Press(LeftShoulder);
            Assert.AreEqual(muted, game.Muted);
            yield return Press(DpadDown);
            yield return Press(South);
            Assert.AreEqual(Mode.Playing, game.State);
            Assert.IsTrue(game.Current.grounded, "Confirm also jumped");
            yield return Press(Start);
            Assert.AreEqual(Mode.Paused, game.State);
            var run = game.Current;
            float time = run.time;
            yield return Press(DpadDown);
            yield return Press(DpadRight);
            Assert.AreEqual(time, run.time);
            yield return Press(South);
            Assert.AreEqual(Mode.Playing, game.State);
            Assert.AreNotSame(run, game.Current, "Restart did not reset the run");
            InputSystem.RemoveDevice(pad);
            yield return null;
            Assert.AreEqual(Mode.Paused, game.State);
            Assert.IsTrue(Visible("Controller disconnected"));
            pad = InputSystem.AddDevice<XInputController>();
            yield return null;
            Assert.AreEqual(Mode.Paused, game.State);
            yield return Press(South);
            Assert.AreEqual(Mode.Playing, game.State);
            yield return Press(Start);
            yield return Press(East);
            Assert.AreEqual(Mode.Title, game.State);
        }

        [UnityTest]
        public IEnumerator StickAndDpad()
        {
            yield return Press(Start);
            Assert.AreEqual(Mode.Playing, game.State);
            InputSystem.QueueStateEvent(pad, new GamepadState { leftStick = new Vector2(.18f,0) });
            yield return null;
            Assert.AreEqual(0, game.Current.velocity.x);
            InputSystem.QueueStateEvent(pad, new GamepadState { leftStick = Vector2.one.normalized });
            for (int i = 0; i < 15; i++) yield return null;
            Assert.AreEqual(Run.Speed, game.Current.velocity.x, .01f);
            InputSystem.QueueStateEvent(pad, new GamepadState(DpadLeft) { leftStick = Vector2.right });
            for (int i = 0; i < 23; i++) yield return null;
            Assert.AreEqual(-Run.Speed, game.Current.velocity.x, .01f);
            yield return Press(North);
            Assert.AreEqual(0, game.Current.feet.x, .01f);
        }

#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
        [UnityTest]
        public IEnumerator MacXboxLayouts()
        {
            foreach (string layout in new[] { "XboxGamepadMacOSNative", "XboxGamepadMacOSWireless" })
            {
                InputSystem.RemoveDevice(pad);
                pad = (Gamepad)InputSystem.AddDevice(layout);
                yield return null;
                // The Mac devices use different raw HID formats. Write through each layout.
                foreach (var button in new[] { South, West, Start, East })
                {
                    using (StateEvent.From(pad, out var e))
                    {
                        pad[button].WriteValueIntoEvent(1f, e);
                        InputSystem.QueueEvent(e);
                    }
                    yield return null;
                    switch (button)
                    {
                        case South: Assert.AreEqual(Mode.Playing, game.State, layout); break;
                        case West: Assert.Greater(game.Current.strike, 0, layout); break;
                        case Start: Assert.AreEqual(Mode.Paused, game.State, layout); break;
                        case East: Assert.AreEqual(Mode.Title, game.State, layout); break;
                    }
                    using (StateEvent.From(pad, out var release))
                    {
                        pad[button].WriteValueIntoEvent(0f, release);
                        InputSystem.QueueEvent(release);
                    }
                    yield return null;
                }
            }
        }
#endif

        [UnityTest]
        public IEnumerator XboxCourseAndReplay()
        {
            yield return Press(South);
            float[] jumps = {14,23,29,36,46,55,80,106,133,143,165,176,185,217,227,238};
            var r = game.Current;
            int next = 0;
            float holdUntil = 0;
            bool glided = false;
            for (int i = 0; i < 60*35 && game.State == Mode.Playing; i++)
            {
                if (next < jumps.Length && r.feet.x >= jumps[next] && r.grounded)
                    holdUntil = r.time + (jumps[next++] == 80 ? 1.4f : .42f);
                var state = r.feet.x < 64 ? new GamepadState(DpadRight)
                    : new GamepadState { leftStick = Vector2.right };
                if (r.time < holdUntil || (r.feet.x > 200 && r.feet.x < 211))
                    state = state.WithButton(South);
                if (i % 20 == 0) state = state.WithButton(West);
                InputSystem.QueueStateEvent(pad, state);
                yield return null;
                glided |= r.gliding;
                Assert.AreEqual(0, r.losses, $"Missed landing at {r.feet}");
            }
            Assert.AreEqual(Mode.Won, game.State, $"Stopped at {r.feet}");
            Assert.IsTrue(glided);
            Assert.AreEqual(3, r.stars);
            Assert.Greater(r.defeats, 0);
            Debug.Log($"Xbox route {r.time:F2}s, {r.coins} coins, {r.stars} stars, {r.defeats} defeats");
            yield return Press(South);
            Assert.AreEqual(Mode.Playing, game.State);
            Assert.AreEqual(0, game.Current.coins);
            Assert.AreEqual(0, game.Current.checkpoint);
        }
    }
}
