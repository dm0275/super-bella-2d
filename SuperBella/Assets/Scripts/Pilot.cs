using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

namespace SuperBella
{
    public enum Mode { Title, Playing, Paused, Won }

    public sealed class Pilot : MonoBehaviour
    {
        [SerializeField] TextAsset course;
        public Course Level { get; private set; }
        public Mode State { get; private set; }
        public Run Current { get; private set; }
        public float Best { get; private set; }
        public bool Muted => sound.muted;

        Soundtrack sound;
        Hud ui;
        Valley valley;
        Art art;
        Camera cam;
        CinemachineBrain brain;
        CinemachineCamera rig;
        Transform target, world;
        float sceneTime, accumulator, look, floorY, finishDelay;
        bool padActive, jump, punch;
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
            ui=new Hud(this,art);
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
            accumulator=sceneTime=look=finishDelay=0;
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
            State=State==Mode.Playing?Mode.Paused:Mode.Playing;
            ui.ScreenChanged();
        }
        public void Confirm()
        {
            if(State==Mode.Paused) Pause();
            else if(State!=Mode.Playing) StartRun();
        }
        void OnApplicationFocus(bool focused)
        {
            if(!focused && State==Mode.Playing) Pause();
        }
        void OnCue(Cue c,Vector2 point)
        {
            valley.Burst(c,point);
            sound.Play(c);
            ui.Respond(c);
            if(c==Cue.Finish)
            {
                finishDelay=.85f;
                if(Best<=0 || Current.time<Best)
                {
                    Best=Current.time;
                    PlayerPrefs.SetFloat(RecordKey,Best);
                    PlayerPrefs.Save();
                }
            }
        }

        void Update()
        {
            var k=Keyboard.current;
            var p=Gamepad.current;
            if(k!=null && k.anyKey.wasPressedThisFrame) padActive=false;
            if(p!=null && (p.buttonSouth.wasPressedThisFrame || p.buttonWest.wasPressedThisFrame ||
                p.leftStick.IsActuated(.3f) || p.dpad.IsActuated())) padActive=true;
            bool pressed=k?.spaceKey.wasPressedThisFrame==true || p?.buttonSouth.wasPressedThisFrame==true;
            bool back=k?.escapeKey.wasPressedThisFrame==true || p?.startButton.wasPressedThisFrame==true;
            if(k?.mKey.wasPressedThisFrame==true) Mute();
            if(back)
            {
                if(State==Mode.Won) Home(); else Pause();
                return;
            }
            if(State!=Mode.Title && (k?.rKey.wasPressedThisFrame==true || p?.buttonNorth.wasPressedThisFrame==true))
            { StartRun(); return; }
            if(State!=Mode.Playing)
            {
                if(State!=Mode.Title && (k?.tKey.wasPressedThisFrame==true || p?.buttonEast.wasPressedThisFrame==true))
                    Home();
                else if(pressed || k?.enterKey.wasPressedThisFrame==true) Confirm();
                return;
            }
            var move=0f;
            if(k!=null)
            {
                if(k.aKey.isPressed || k.leftArrowKey.isPressed) --move;
                if(k.dKey.isPressed || k.rightArrowKey.isPressed) ++move;
            }
            if(p!=null && move==0)
            {
                move=p.dpad.x.ReadValue();
                if(move==0) move=p.leftStick.x.ReadValue();
                if(Mathf.Abs(move)<.15f) move=0;
            }
            jump|=pressed;
            punch|=k?.xKey.wasPressedThisFrame==true || p?.buttonWest.wasPressedThisFrame==true;
            var held=k?.spaceKey.isPressed==true || p?.buttonSouth.isPressed==true;
            accumulator+=Mathf.Min(.1f,Time.deltaTime);
            while(accumulator>=Run.Step)
            {
                bool returning=Current.Returning;
                Current.Tick(new Command{move=move,jump=jump,held=held,punch=punch});
                jump=punch=false;
                accumulator-=Run.Step;
                if(returning && !Current.Returning) { rig.PreviousStateIsValid=false; look=0; }
            }
            if(Current.finished && (finishDelay-=Time.deltaTime)<=0)
            {
                State=Mode.Won;
                ui.ScreenChanged();
            }
        }

        void LateUpdate()
        {
            float dt=State==Mode.Paused?0:Time.deltaTime;
            sceneTime+=dt;
            bool title=State==Mode.Title;
            float height=Mathf.Max(10,14.5f/cam.aspect);
            rig.Lens.OrthographicSize=height/2;
            var r=Current;
            if(r.grounded) floorY=r.feet.y;
            float y=Mathf.Clamp(floorY,0,2)+2.45f;
            y=Mathf.Max(y,r.feet.y+.38f);
            look=Mathf.MoveTowards(look,r.velocity.x*.19f,dt*6);
            float x=Mathf.Max(Level.start+3.7f,r.feet.x+2.05f+look);
            target.position=title?new Vector3(3.9f+Mathf.Sin(sceneTime*.25f)*.56f,2.45f,0):
                new Vector3(Mathf.Min(x,Level.finish),y,0);
            if(dt>0)
            {
                brain.ManualUpdate();
                if(valley.shake>0) cam.transform.position+=(Vector3)(Random.insideUnitCircle*valley.shake);
            }
            valley.Draw(cam,dt,sceneTime,title);
            ui.Draw(sceneTime,dt,padActive);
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
