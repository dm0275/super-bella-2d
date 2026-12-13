using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using static SuperBella.Palette;

namespace SuperBella
{
    public sealed class Hud
    {
        readonly Art art;
        readonly Font font;
        readonly Pilot game;
        readonly RectTransform root, title, hud, modal, logo, cat, progress, hint, volume;
        readonly Text clock, count, message, toast, heading, summary, primary, secondary, best, caption;
        readonly Image flash, muteLine;
        readonly Image[] hearts = new Image[3], stars;
        readonly Image[] twinkles = new Image[7];
        readonly RectTransform homeButton, restart;
        readonly Color panel=Fade(Ink,.86f);
        float toastTime, pulse;

        RectTransform Box(Transform parent,string name,float x,float y,float w,float h)
        {
            var rt=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent,false);
            rt.anchorMin=rt.anchorMax=new Vector2(.5f,.5f);
            rt.sizeDelta=new Vector2(w,h);
            rt.anchoredPosition=new Vector2(x,-y);
            return rt;
        }

        Image Icon(Transform p, Sprite s,float x,float y,float w,float h,Color c)
        {
            var a=Box(p,s==null?"Fill":s.name,x,y,w,h).gameObject.AddComponent<Image>();
            a.sprite=s;
            a.color=c;
            a.raycastTarget=false;
            if(s==art.capsule)
            {
                a.type=Image.Type.Sliced;
                a.pixelsPerUnitMultiplier=Mathf.Max(1,96/Mathf.Min(w,h));
            }
            return a;
        }
        RectTransform Pill(Transform p,float x,float y,float w,float h,Color c) =>
            Icon(p,art.capsule,x,y,w,h,c).rectTransform;

        Text Label(Transform p,string value,float x,float y,int size,float width,Color c,bool edge=false)
        {
            var a=Box(p,value,x,y,width,size*1.6f).gameObject.AddComponent<Text>();
            a.font=font;
            a.text=value;
            a.alignment=TextAnchor.MiddleCenter;
            a.fontSize=size;
            a.color=c;
            a.raycastTarget=false;
            a.horizontalOverflow=HorizontalWrapMode.Overflow;
            a.verticalOverflow=VerticalWrapMode.Overflow;
            if(edge)
            {
                var stroke=a.gameObject.AddComponent<Outline>();
                stroke.effectDistance=Vector2.one*(size*.065f);
                stroke.effectColor=Ink;
                stroke.useGraphicAlpha=true;
            }
            return a;
        }

        void Tap(RectTransform rt,Action click)
        {
            var hit=rt.GetComponent<Image>();
            hit.raycastTarget=true;
            var button=rt.gameObject.AddComponent<Button>();
            button.targetGraphic=hit;
            button.navigation=new Navigation { mode=Navigation.Mode.None };
            button.onClick.AddListener(()=>click());
        }

        Text ActionButton(RectTransform parent, string text,float x,float y,Action click)
        {
            var outline=Pill(parent,x,y,339,101,Ink);
            Pill(outline,0,-2,326,89,Orange);
            Pill(outline,0,-9,326,77,Cream);
            Pill(outline,0,-6,324,75,Gold);
            Icon(outline,art.play,-105,-6,41,46,Ink);
            var label=Label(outline,text,22,-6,43,210,Ink);
            Tap(outline,click);
            return label;
        }

        public Hud(Pilot pilot, Art art)
        {
            game=pilot;
            this.art=art;
            font=Resources.Load<Font>("LilitaOne");
            var canvas=new GameObject("Sunbell HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1600,900);
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            new GameObject("Menu input",typeof(EventSystem),typeof(InputSystemUIInputModule));
            root=Box(canvas.transform,"Stage",0,0,1600,900);
            title=Box(root,"Title",0,0,1600,900);
            logo=Icon(title,art.logo,-301,-177,716,431,Neutral).rectTransform;
            cat=Icon(title,art.bella[5],349,-12,674,640,Neutral).rectTransform;
            for(int i=0;i<twinkles.Length;i++)
            {
                float a=i*.54f-1.6f;
                twinkles[i]=Icon(title,art.sparkle,373+344*Mathf.Cos(a),-6+339*Mathf.Sin(a),32,32,Cream);
            }
            var name=Pill(title,-300,86,352,57,panel);
            Label(name,game.Level.title,0,-1,32,291,Cream);
            Icon(name,art.star,-144,0,33,32,Neutral);
            Icon(name,art.star,144,0,33,32,Neutral);
            ActionButton(title,"PLAY",-300,199,game.StartRun);
            caption=Label(title,"",0,377,26,960,Cream,true);
            best=Label(title,"",-300,285,27,600,Cream,true);
            hud=Box(root,"Run",0,0,1600,900);
            var lives=Pill(hud,-679,-379,182,66,panel);
            for(int i=0;i<3;i++) hearts[i]=Icon(lives,art.heart,-53+53*i,0,51,47,Neutral);
            var coins=Pill(hud,-500,-379,154,66,panel);
            Icon(coins,art.coin,-44,0,52,52,Neutral);
            count=Label(coins,"0",19,-1,39,92,Cream);
            stars=new Image[game.Level.stars.Length];
            var collection=Pill(hud,-679,-312,182,55,panel);
            for(int i=0;i<stars.Length;i++) stars[i]=Icon(collection,art.star,-53+53*i,0,46,44,Neutral);
            var route=Pill(hud,0,-379,369,46,panel);
            Pill(route,-5,0,312,13,Fade(Sky,.55f));
            progress=Pill(route,-161,0,13,13,Gold);
            progress.pivot=new Vector2(0,.5f);
            foreach(var flag in game.Level.flags)
                Icon(route,art.capsule,-161+312*flag.x/game.Level.finish,0,18,18,Cream);
            Icon(route,art.flag,155,-6,49,52,Neutral);
            var timer=Pill(hud,572,-379,192,66,panel);
            clock=Label(timer,"",0,0,33,192,Cream);
            var pause=Pill(hud,724,-379,68,68,panel);
            Pill(pause,-9,0,10,30,Cream);
            Pill(pause,9,0,10,30,Cream);
            Tap(pause,game.Pause);
            hint=Pill(hud,0,364,500,55,panel);
            message=Label(hint,"",0,-1,27,684,Cream);
            toast=Label(hud,"",0,-257,47,920,Gold,true);
            flash=Icon(root,null,0,0,6000,6000,Fade(Red,0));

            modal=Box(root,"Result or pause",0,0,1600,900);
            Icon(modal,null,0,0,6000,6000,Fade(Ink,.52f));
            var card=Pill(modal,0,0,770,573,Ink);
            Icon(card,art.star,0,-272,126,120,Neutral);
            heading=Label(card,"",0,-164,69,746,Gold);
            summary=Label(card,"",0,-65,32,700,Cream);
            secondary=Label(card,"",0,0,29,720,Sky);
            primary=ActionButton(card,"",0,102,game.Confirm);
            homeButton=Pill(card,-110,208,180,51,Fade(Sky,.22f));
            Label(homeButton,"TITLE",0,-1,26,180,Cream);
            Tap(homeButton,game.Home);
            var retry=Pill(card,110,208,180,51,Fade(Sky,.22f));
            Label(retry,"RESTART",0,-1,26,180,Cream);
            Tap(retry,game.StartRun);
            restart=retry;

            volume=Pill(root,724,-379,68,68,panel);
            Icon(volume,null,-14,0,10,15,Cream);
            Icon(volume,art.play,-7,0,24,43,Cream).rectTransform.localRotation=Quaternion.Euler(0,0,180);
            for(int i=0;i<3;i++) Pill(volume,6+6*i,0,3,9+8*i,Cream);
            muteLine=Pill(volume,0,0,46,6,Red).GetComponent<Image>();
            muteLine.rectTransform.localRotation=Quaternion.Euler(0,0,48);
            Tap(volume,game.Mute);
        }

        public static string TimeText(float s)
        {
            int ticks=Mathf.FloorToInt(s*100);
            return $"{ticks/6000:00}:{ticks/100%60:00}.{ticks%100:00}";
        }

        public void ScreenChanged()
        {
            bool home=game.State==Mode.Title, playing=game.State==Mode.Playing, won=game.State==Mode.Won;
            title.gameObject.SetActive(home);
            hud.gameObject.SetActive(playing);
            modal.gameObject.SetActive(!playing && !home);
            volume.gameObject.SetActive(!playing);
            var r=game.Current;
            best.text=game.Best>0?"BEST   "+TimeText(game.Best):"";
            heading.text=won?"COURSE CLEAR!":"PAUSED";
            summary.text=won?$"{r.coins} / {r.totalCoins} COINS      {r.stars} / {stars.Length} STARS      {r.defeats} BUGS":
                "MOVE   A / D       JUMP   SPACE       PUNCH   X";
            secondary.text=won?$"{TimeText(r.time)}     BEST   {TimeText(game.Best)}     RETRIES   {r.losses}":
                "Hold jump to glide. Stomp bugs to bounce.";
            primary.text=won?"REPLAY":"RESUME";
            restart.gameObject.SetActive(!won);
            homeButton.anchoredPosition=new Vector2(won?0:-110,-208);
            if(!playing || r.time==0) { toastTime=0; flash.color=Fade(Red,0); }
        }
        public void Respond(Cue c)
        {
            if(c==Cue.Coin) pulse=.18f;
            if(c==Cue.Hurt || c==Cue.Fall) flash.color=Fade(Red,.38f);
            if(c==Cue.Star || c==Cue.Flag || c==Cue.Fall)
            {
                toast.text=c==Cue.Flag?"CHECKPOINT!":c==Cue.Star?"SUN STAR!":"TRY AGAIN!";
                toastTime=c==Cue.Fall?.65f:1.15f;
            }
        }
        public void Draw(float t,float dt,bool pad)
        {
            muteLine.enabled=game.Muted;
            if(game.State==Mode.Title)
            {
                logo.localRotation=Quaternion.Euler(0,0,-2+Mathf.Sin(t*1.8f)*1.2f);
                cat.anchoredPosition=new Vector2(349+6*Mathf.Cos(t*2),12+16*Mathf.Sin(t*2));
                for(int i=0;i<twinkles.Length;i++) twinkles[i].transform.localScale=Vector3.one*(.84f+.64f*Mathf.Sin(i*2+t*3.5f));
                caption.text=pad?"LEFT STICK   MOVE        A   JUMP & GLIDE        X   PUNCH        MENU   PAUSE":
                    "A / D   MOVE        SPACE   JUMP & GLIDE        X   PUNCH        ESC   PAUSE";
                return;
            }
            if(game.State==Mode.Paused)
                summary.text=pad?"MOVE   LEFT STICK       JUMP   A       PUNCH   X":"MOVE   A / D       JUMP   SPACE       PUNCH   X";
            if(game.State!=Mode.Playing) return;
            var r=game.Current;
            float fraction=Mathf.InverseLerp(r.level.start,r.level.finish,r.feet.x);
            progress.sizeDelta=new Vector2(Mathf.Max(13,fraction*312),13);
            for(int i=0;i<hearts.Length;i++) hearts[i].color=i<r.health?Neutral:Fade(Cream,.32f);
            for(int i=0;i<stars.Length;i++) stars[i].color=i<r.stars?Neutral:Fade(Cream,.38f);
            clock.text=TimeText(r.time);
            count.text=r.coins.ToString();
            pulse=Mathf.Max(0,pulse-dt);
            count.transform.localScale=Vector3.one*(1+pulse*1.3f);
            toastTime-=dt;
            toast.enabled=toastTime>0;
            toast.transform.localScale=Vector3.one*Mathf.Clamp01(toastTime*4);
            flash.color=Fade(Red,Mathf.Max(0,flash.color.a-dt*1.4f));
            string tip="";
            foreach(var h in r.level.hints)
                if(r.feet.x>=h.x && r.feet.x<h.end) { tip=pad?h.pad:h.keys; break; }
            hint.gameObject.SetActive(tip!="");
            if(message.text!=tip)
            {
                message.text=tip;
                hint.sizeDelta=new Vector2(message.preferredWidth+65,57);
            }
        }
    }
}
