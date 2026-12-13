using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

namespace SuperBella
{
    public enum Mode { Title, Playing, Paused, Celebrating, Won }

    // The presentation clock starts only after the simulation has locked the score.
    internal static class Victory
    {
        public const float Landing=.64f, Stand=1.04f, Wink=1.58f, Results=2.5f;
        public const float Zoom=1.2f;
    }

    public sealed class Pilot : MonoBehaviour
    {
        [SerializeField] TextAsset course;
        public Course Level { get; private set; }
        public Mode State { get; private set; }
        public Run Current { get; private set; }
        public float Best { get; private set; }
        public float VictoryTime { get; private set; }
        public bool NewRecord { get; private set; }
        public bool Muted => sound.muted;

        Soundtrack sound;
        Hud ui;
        Valley valley;
        Art art;
        Camera cam;
        CinemachineBrain brain;
        CinemachineCamera rig;
        Transform target, world;
        float sceneTime, accumulator, look, floorY;
        bool jump, punch;
        readonly PilotControls controls = new();
        string RecordKey => "Best."+Level.id;

        void Start()
        {
            Level=JsonUtility.FromJson<Course>(course.text);
            Best=PlayerPrefs.GetFloat(RecordKey);
            art=new Art();
            sound=new Soundtrack(gameObject);
            cam=Camera.main;
            brain=cam.gameObject.AddComponent<CinemachineBrain>();
            brain.UpdateMethod=CinemachineBrain.UpdateMethods.ManualUpdate;
            target=new GameObject("Camera target").transform;
            rig=new GameObject("Valley camera").AddComponent<CinemachineCamera>();
            rig.Lens=LensSettings.FromCamera(cam);
            rig.Follow=target;
            var composer=rig.gameObject.AddComponent<CinemachinePositionComposer>();
            composer.Damping=new Vector3(.32f,.42f,0);
            controls.Connect(Gamepad.current);
            ui=new Hud(this,art,sound);
            ResetTo(Mode.Title);
        }

        void ResetTo(Mode next)
        {
            if(world) { world.gameObject.SetActive(false); Destroy(world.gameObject); }
            world=new GameObject(Level.title).transform;
            Current=new Run(Level);
            valley=new Valley(world,art,Current);
            Current.Effect+=OnCue;
            State=next;
            accumulator=sceneTime=look=VictoryTime=0;
            NewRecord=false;
            sound.ResetVictory();
            jump=punch=false;
            floorY=Current.feet.y;
            rig.PreviousStateIsValid=false;
            ui.ScreenChanged();
        }
        public void StartRun()
        {
            sound.Play(Cue.Flag);
            ResetTo(Mode.Playing);
        }
        public void Home() => ResetTo(Mode.Title);
        public void Mute() => sound.Toggle();
        public void Pause()
        {
            if(State!=Mode.Playing && State!=Mode.Paused || Current.finished) return;
            jump=punch=false;
            State=State==Mode.Playing?Mode.Paused:Mode.Playing;
            ui.ScreenChanged();
        }
        public void Confirm()
        {
            if(State==Mode.Paused) Pause();
            else if(State==Mode.Title || State==Mode.Won) StartRun();
        }
        void OnEnable() => InputSystem.onDeviceChange += DeviceChanged;
        void OnDisable() => InputSystem.onDeviceChange -= DeviceChanged;

        void DeviceChanged(InputDevice device, InputDeviceChange change)
        {
            if (device is not Gamepad pad || ui == null) return;
            switch (change)
            {
                case InputDeviceChange.Added:
                case InputDeviceChange.Reconnected:
                case InputDeviceChange.Enabled:
                    if (controls.Active == null && State != Mode.Playing) controls.Connect(pad);
                    break;
                case InputDeviceChange.Disabled:
                case InputDeviceChange.Disconnected:
                case InputDeviceChange.Removed:
                    if (controls.Lost(pad) && State == Mode.Playing) Pause();
                    break;
            }
        }

        void OnApplicationFocus(bool focused)
        {
            if(!focused && State==Mode.Playing) Pause();
        }
        void OnCue(Cue c,Vector2 point)
        {
            if(c!=Cue.Finish) valley.Burst(c,point);
            sound.Play(c);
            ui.Respond(c);
            if(c==Cue.Finish)
            {
                State=Mode.Celebrating;
                NewRecord=Best<=0 || Current.time<Best;
                if(NewRecord)
                {
                    Best=Current.time;
                    PlayerPrefs.SetFloat(RecordKey,Best);
                    PlayerPrefs.Save();
                }
                ui.ScreenChanged();
            }
        }

        void Update()
        {
            controls.Read();
            if (controls.Mute) Mute();
            if (Current.finished)
            {
                VictoryTime+=Time.deltaTime;
                if (State==Mode.Celebrating)
                {
                    if (VictoryTime>=Victory.Results)
                    {
                        State=Mode.Won;
                        ui.ScreenChanged();
                    }
                    return;
                }
            }
            if (controls.Pause)
            {
                if (State == Mode.Title && controls.Active != null) StartRun();
                else if (State == Mode.Won) Home();
                else Pause();
                return;
            }
            if (State != Mode.Title && controls.Restart) { StartRun(); return; }
            if (State != Mode.Playing)
            {
                if (State != Mode.Title && controls.Home) Home();
                else if (controls.Active != null) ui.MenuInput(controls.Navigate, controls.Confirm);
                else if (controls.Confirm) Confirm();
                return;
            }

            var input = controls.Action;
            jump |= input.jump;
            punch |= input.punch;
            accumulator+=Mathf.Min(.1f,Time.deltaTime);
            while(!Current.finished && accumulator>=Run.Step)
            {
                bool returning=Current.Returning;
                Current.Tick(new Command{move=input.move,jump=jump,held=input.held,punch=punch});
                jump=punch=false;
                accumulator-=Run.Step;
                if(returning && !Current.Returning) { rig.PreviousStateIsValid=false; look=0; }
            }
        }

        void LateUpdate()
        {
            float dt=State==Mode.Paused?0:Time.deltaTime;
            sceneTime+=dt;
            bool title=State==Mode.Title;
            float height=Mathf.Max(10,14.5f/cam.aspect);
            float zoom=Mathf.SmoothStep(1,Victory.Zoom,VictoryTime/1.25f);
            rig.Lens.OrthographicSize=height/(2*zoom);
            var r=Current;
            if(r.grounded) floorY=r.feet.y;
            float y=Mathf.Clamp(floorY,0,2)+2.45f;
            y=Mathf.Max(y,r.feet.y+.38f);
            look=Mathf.MoveTowards(look,r.velocity.x*.19f,dt*6);
            float x=Mathf.Max(Level.start+3.7f,r.feet.x+2.05f+look);
            target.position=title?new Vector3(3.9f+Mathf.Sin(sceneTime*.25f)*.56f,2.45f,0):
                new Vector3(Mathf.Min(x,Level.finish),y,0);
            if(r.finished)
            {
                // Leave the gate and Bella in view beside the results card.
                float pan=Mathf.SmoothStep(0,1,(VictoryTime-2.02f)/.62f);
                float offset=Mathf.Min(4.5f,rig.Lens.OrthographicSize*cam.aspect*.43f);
                target.position=new Vector3(r.feet.x+offset*pan,
                    Mathf.Lerp(y,r.feet.y+1.78f,Mathf.InverseLerp(1,Victory.Zoom,zoom)),0);
            }
            if(dt>0)
            {
                brain.ManualUpdate();
                if(valley.shake>0) cam.transform.position+=(Vector3)(Random.insideUnitCircle*valley.shake);
            }
            valley.Draw(cam,dt,sceneTime,title,VictoryTime);
            ui.Draw(sceneTime,dt,controls.Labels,controls.Disconnected);
        }

#if UNITY_EDITOR
        void OnDrawGizmos()
        {
            if(Application.isPlaying || !course) return;
            var layout=JsonUtility.FromJson<Course>(course.text);
            Gizmos.color=Palette.Leaf;
            foreach(var s in layout.terrain)
                Gizmos.DrawCube(new Vector2(s.x+s.width/2,s.y-.12f),new Vector3(s.width,.24f,.1f));
            foreach(var item in layout.PlaceItems())
            {
                Gizmos.color=item.type==Course.Item.Heart?Palette.Red:Palette.Gold;
                Gizmos.DrawSphere(item.point,item.type==Course.Item.Star?.47f:.18f);
            }
            Gizmos.color=Palette.Red;
            foreach(var b in layout.bugs)
                Gizmos.DrawLine(new Vector2(b.left,b.y+.5f),new Vector2(b.right,b.y+.5f));
            foreach(var f in layout.flags) Gizmos.DrawLine(f,f+Vector2.up*2);
            Gizmos.color=Palette.Sky;
            foreach(var f in layout.flowers) Gizmos.DrawSphere(f,.52f);
            Gizmos.DrawCube(new Vector2(layout.finish,2),new Vector3(4,4,.1f));
        }
#endif
    }
}
