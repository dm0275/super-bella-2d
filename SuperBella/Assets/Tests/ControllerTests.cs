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
        public IEnumerator VictoryFreezesCombatAndClearsSurvivors()
        {
            yield return Press(South);
            var r=game.Current;
            r.feet=new Vector2(game.Level.finish-1,0);
            r.velocity=Vector2.right*Run.Speed;
            float lens=Camera.main.orthographicSize;
            InputSystem.QueueStateEvent(pad,new GamepadState(DpadRight));
            for(int i=0;i<20 && !r.finished;i++) yield return null;
            Assert.AreEqual(Mode.Celebrating,game.State);
            Assert.AreEqual(Vector2.zero,r.velocity);
            float finishTime=r.time;
            int coins=r.coins;
            var scarab=r.bugs[^1];
            var bug=System.Array.Find(Object.FindObjectsByType<SpriteRenderer>(),
                s=>s.name=="scarab" && s.transform.position.x>240);
            Assert.IsNotNull(bug);
            var pose=bug.sprite;
            // Update has locked the simulation. LateUpdate will draw this final position.
            Vector3 position=scarab.feet;
            yield return Press(North);
            yield return Press(Start);
            yield return Press(South);
            Assert.AreEqual(Mode.Celebrating,game.State);
            Assert.AreSame(r,game.Current);
            for(int i=0;i<25;i++) yield return null;
            Assert.IsTrue(bug.enabled);
            Assert.AreSame(pose,bug.sprite);
            Assert.AreEqual(position,bug.transform.position);
            for(int i=0;i<15;i++) yield return null;
            Assert.IsTrue(GameObject.Find("Golden shockwave").GetComponent<SpriteRenderer>().enabled);
            var bella=GameObject.Find("Bella").GetComponent<SpriteRenderer>();
            Assert.AreEqual("victory",bella.sprite.name);
            var landing=bella.sprite;
            for(int i=0;i<65;i++) yield return null;
            Assert.IsFalse(bug.enabled);
            Assert.AreNotSame(landing,bella.sprite);
            Assert.AreEqual(2,scarab.hp);
            Assert.AreEqual(0,r.defeats);
            Assert.AreEqual(lens/1.2f,Camera.main.orthographicSize,.01f);
            var wink=bella.sprite;
            for(int i=0;i<150;i++) yield return null;
            Assert.AreSame(wink,bella.sprite);
            Assert.AreEqual(finishTime,r.time);
            Assert.AreEqual(Mode.Won,game.State);
            Assert.AreEqual(coins,r.coins);
            Assert.IsTrue(Visible($"{coins} / {r.totalCoins}"));
            Assert.AreEqual(0,r.stars);
            foreach(var star in GameObject.Find("Rewards").GetComponentsInChildren<Image>())
                if(star.sprite.name=="relics") Assert.AreNotEqual(Color.white,star.color);
            yield return Press(East);
            Assert.AreEqual(Mode.Title,game.State);
            Assert.AreEqual(lens,Camera.main.orthographicSize,.01f);
        }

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
            Assert.AreEqual(Mode.Celebrating, game.State, $"Stopped at {r.feet}");
            float finishTime=r.time;
            int defeats=r.defeats;
            for(int i=0;i<160 && game.State==Mode.Celebrating;i++) yield return null;
            Assert.AreEqual(Mode.Won,game.State);
            Assert.IsTrue(Visible("COURSE CLEAR!"));
            for(int i=0;i<36;i++) yield return null;
            Assert.IsFalse(Visible($"{r.coins} / {r.totalCoins}"));
            for(int i=0;i<72;i++) yield return null;
            Assert.IsTrue(Visible($"{r.coins} / {r.totalCoins}"));
            Assert.AreEqual(game.NewRecord,Visible("NEW RECORD!"));
            Assert.AreEqual(defeats,r.defeats);
            Assert.AreEqual(finishTime,r.time);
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
