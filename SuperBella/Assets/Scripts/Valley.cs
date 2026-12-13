using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static SuperBella.Palette;
using static SuperBella.Art;

namespace SuperBella
{
    // The view reads the simulation. Parallax, screen shake and animation never move hit boxes.
    public sealed class Valley
    {
        readonly Transform root;
        readonly Art art;
        readonly Run run;
        readonly SpriteRenderer sky, hero, contact, distant, titleTree, titleBush;
        readonly SpriteRenderer[] loot, enemies, flags, glints;
        readonly List<SpriteRenderer> islands=new();
        readonly List<SpriteRenderer> motes=new();
        readonly Queue<SpriteRenderer> pool=new();
        readonly List<Spark> flying=new();
        struct Spark { public SpriteRenderer sprite; public Vector2 speed; public float age, size; }
        readonly SpriteRenderer wave, rim, glow, twinkle;
        float stride, enemyTime, previousVictory;
        public float shake;

        public Valley(Transform root,Art art,Run run)
        {
            this.root=root;
            this.art=art;
            this.run=run;
            var level=run.level;
            sky=Make(art.valley,-80,"Sunbell Falls");
            distant=Make(art.island,-61);
            titleTree=Make(art.tree,-10);
            titleBush=Make(art.bush,14);
            for(int i=0;i<4;i++) islands.Add(Make(art.island,-60));
            for(int i=0;i<50;i++) motes.Add(Make(art.sparkle,11));

            int n=0;
            foreach(var ground in level.terrain)
            {
                int segments=ground.ledge?1:Max(1,RoundToInt(ground.width/10));
                // Overlap the irregular rock edges inside a continuous platform.
                float overlap=segments>1?.66f:0;
                float w=(ground.width+overlap*(segments-1))/segments;
                for(int j=0;j<segments;j++)
                {
                    var tile=Make(ground.ledge?art.ledge:art.cliff,ground.ledge?-1:-4);
                    tile.flipX=(n++%2)==0;
                    Place(tile,new Vector2(ground.x+(w-overlap)*j+w*.5f,ground.y),w+.21f,
                        ground.ledge?Clamp(w*.245f,1,1.48f):6.9f);
                }
                if(ground.ledge) continue;
                if(ground.width>=8 && ground.x>0)
                {
                    var trunk=Make(art.tree,-25);
                    trunk.flipX=n%2==0;
                    trunk.color=Neutral;
                    float height=5.6f+n%4;
                    SetHeight(trunk,new Vector2(ground.x+height*.39f,ground.y-.23f),height);
                }
                for(int i=0; i<2; i++)
                {
                    var f=Make(art.bush,-8);
                    f.flipX=i==1;
                    SetHeight(f,new Vector2(ground.x+(i==0?1:ground.width-1.2f),ground.y-.14f),1.3f+.45f*(n%3));
                }
            }
            SetHeight(Make(art.tree,-20),new Vector2(-4.45f,-.32f),9.7f);
            SetHeight(Make(art.bush,-6),new Vector2(-2.85f,-.1f),2.15f);
            SetHeight(Make(art.gate,-6),new Vector2(level.finish,level.terrain[level.terrain.Length-1].y-.1f),5.4f);
            foreach(var pos in level.flowers) SetHeight(Make(art.bloom,1),pos-Vector2.up*.08f,.87f);
            flags=new SpriteRenderer[level.flags.Length];
            for(int i=0;i<flags.Length;i++) flags[i]=Make(art.flag,-3);
            loot=new SpriteRenderer[run.items.Length];
            glints=new SpriteRenderer[loot.Length];
            for(int i=0;i<loot.Length;i++)
            {
                var type=run.items[i].type;
                loot[i]=Make(type==Course.Item.Star?art.star:type==Course.Item.Heart?art.heart:art.coin,3);
                glints[i]=Make(art.sparkle,4);
            }
            enemies=new SpriteRenderer[run.bugs.Length];
            for(int i=0;i<enemies.Length;i++) enemies[i]=Make(art.bugs[0],5,run.bugs[i].path.type);
            contact=Make(art.shadow,2,"Contact shadow");
            hero=Make(art.bella[4],8,"Bella");
            wave=Make(art.ring,6,"Golden shockwave");
            rim=Make(art.ring,7,"Shockwave rim");
            glow=Make(art.shadow,6,"Landing light");
            twinkle=Make(art.sparkle,9,"Wink");
            for(int i=0;i<80;i++) pool.Enqueue(Make(art.sparkle,12));
        }

        SpriteRenderer Make(Sprite sprite,int order,string name=null)
        {
            var go=new GameObject(name??sprite.name);
            go.transform.SetParent(root,false);
            var sr=go.AddComponent<SpriteRenderer>();
            sr.sprite=sprite;
            sr.sortingOrder=order;
            sr.enabled=false;
            return sr;
        }
        static void Place(SpriteRenderer s,Vector2 p,float w,float h)
        {
            s.enabled=true;
            s.transform.position=p;
            var size=s.sprite.bounds.size;
            s.transform.localScale=new Vector3(w/size.x,h/size.y,1);
        }
        static void SetHeight(SpriteRenderer s, Vector2 p,float h) => Place(s,p,h*Aspect(s.sprite),h);

        public void Burst(Cue cue,Vector2 pos)
        {
            int count=cue switch {
                Cue.Finish=>48, Cue.Star or Cue.Flag=>30, Cue.Break or Cue.Hurt=>19,
                Cue.Land or Cue.Jump=>5, _=>9 };
            if(cue==Cue.Hurt || cue==Cue.Break || cue==Cue.Hit) shake=.14f;
            for(int i=0;i<count && pool.Count>0;i++)
            {
                var s=pool.Dequeue();
                s.transform.position=pos;
                s.sprite=art.sparkle;
                // Keep the landing burst behind Bella so her face stays readable.
                s.sortingOrder=run.finished?7:12;
                if(cue==Cue.Finish)
                {
                    // Two upward fans leave the face clear during the wink.
                    s.sprite=i%3==0?art.sparkle:art.capsule;
                    s.color=i%3==0?Gold:i%3==1?Sky:Red;
                    float side=i%2==0?1:-1;
                    s.transform.position+=Vector3.right*(side*.77f);
                    flying.Add(new Spark { sprite=s, speed=new Vector2(side*Random.Range(.65f,5f),Random.Range(5f,10f)),
                        size=Random.Range(.14f,.31f),age=Random.Range(1.2f,1.7f) });
                    continue;
                }
                s.color=i%3==0?Cream:cue==Cue.Hurt?Red:cue==Cue.Jump || cue==Cue.Land?Leaf:Gold;
                float speed=count<8?2:count<30?4:8;
                flying.Add(new Spark { sprite=s,speed=Random.insideUnitCircle*speed+Vector2.up*(speed*.63f),
                    size=Random.Range(.12f,.42f),age=count>=30?1.1f:.48f });
            }
        }

        public void Draw(Camera cam,float dt,float t,bool title,float victory)
        {
            Vector2 center=cam.transform.position;
            float h=cam.orthographicSize*2,w=h*cam.aspect;
            float sw=Max(w+.6f,(h+1)*Aspect(art.valley));
            SetHeight(sky,center+new Vector2((sw-w)*(.02f-.44f*run.feet.x/run.level.finish),-Min(.44f,.12f*(center.y-2.5f))),sw/Aspect(art.valley));
            for(int i=0;i<islands.Count;i++)
            {
                var s=islands[i];
                float x=Repeat(6+17*i-center.x*.36f+Sin(t*.18f),68)-34;
                s.color=Neutral;
                SetHeight(s,center+new Vector2(x,-2.9f+.5f*Sin(t*.42f+i*2.4f)-.24f*(center.y-2.5f)),4.8f+i%3);
                s.flipX=i%2==0;
            }
            distant.enabled=titleTree.enabled=titleBush.enabled=title;
            if(title)
            {
                SetHeight(distant,center+new Vector2(.03f*w,-.26f*h),.56f*h);
                SetHeight(titleTree,center+new Vector2(w*.52f,-h*.35f),h*1.03f);
                SetHeight(titleBush,center+new Vector2(w*.47f,-h*.56f),h*.42f);
            }
            for(int i=0;i<motes.Count;i++)
            {
                float x=Repeat(i*7.31f+t*.38f-center.x*.82f,w)-w*.5f;
                float y=Repeat(i*5.31f+t*.3f+Sin(i+t)*.17f,h)-h*.5f;
                var s=motes[i];
                s.color=Fade(Cream,.52f+.44f*Sin(i+t*3));
                SetHeight(s,center+new Vector2(x,y),.06f+.04f*(i%4));
            }
            for(int i=0;i<loot.Length;i++)
            {
                var a=run.items[i];
                if(title || a.taken || Abs(a.point.x-center.x)>w*.55f+1)
                { loot[i].enabled=glints[i].enabled=false; continue; }
                float phase=3*t+i*.64f;
                float size=a.type==Course.Item.Star?1.06f:a.type==Course.Item.Heart?.78f:.61f;
                Vector2 pos=a.point+Vector2.up*(.085f*Sin(phase));
                Place(loot[i],pos,size*(.89f+.11f*Sin(phase)),size);
                SetHeight(glints[i],pos+new Vector2(-.28f,.27f)*size,.36f*size*Pow(.5f+.5f*Sin(phase*1.45f),3));
            }
            for(int i=0;i<flags.Length;i++)
            {
                var s=flags[i];
                s.color=i<run.checkpoint?Neutral:Fade(Neutral,.7f);
                SetHeight(s,run.level.flags[i],i<run.checkpoint?2.75f:2.15f);
            }
            if(!run.finished) enemyTime=t;
            float radius=WaveRadius(victory);
            for(int i=0;i<enemies.Length;i++)
            {
                var bug=run.bugs[i];
                var s=enemies[i];
                if(bug.hp==0 || title) { s.enabled=false; continue; }
                if(run.finished)
                {
                    float distance=Vector2.Distance(bug.feet,run.feet);
                    if(distance<=radius || victory>=Victory.Results)
                    {
                        if(s.enabled && Abs(bug.feet.x-center.x)<w*.5f+1)
                            Burst(Cue.Star,bug.feet+Vector2.up*.6f);
                        s.enabled=false;
                        continue;
                    }
                }
                int pose=FloorToInt(enemyTime*(bug.Flying?21:8))%2;
                s.sprite=art.bugs[pose*3+(bug.Flying?1:bug.Tank?2:0)];
                s.flipX=bug.facing==1;
                s.color=bug.stun>0 ? Red : Neutral;
                float size=bug.Tank?1.25f:bug.Flying?1.28f:.97f;
                SetHeight(s,bug.feet,size*(1+.025f*Sin(17*enemyTime)));
            }

            if(run.finished) DrawVictory(victory,radius);
            else if(!title) DrawBella(dt,t);
            else hero.enabled=contact.enabled=false;
            for(int i=flying.Count-1;i>=0;i--)
            {
                var f=flying[i];
                f.age-=dt;
                if(f.age<=0)
                {
                    f.sprite.enabled=false;
                    f.sprite.transform.rotation=Quaternion.identity;
                    pool.Enqueue(f.sprite);
                    flying.RemoveAt(i);
                    continue;
                }
                f.speed.y-=dt*12;
                Vector2 point=(Vector2)f.sprite.transform.position+dt*f.speed;
                float size=f.size*Min(1,f.age*3);
                if(f.sprite.sprite==art.capsule)
                {
                    f.sprite.transform.Rotate(0,0,dt*360*f.speed.x);
                    Place(f.sprite,point,size*.42f,size);
                }
                else SetHeight(f.sprite,point,size);
                flying[i]=f;
            }
            shake=Max(0,shake-dt);
        }

        static float WaveRadius(float t) => (t-Victory.Landing)*14;

        void DrawVictory(float t,float radius)
        {
            Vector2 feet=run.feet;
            float impact=t-Victory.Landing;
            if(previousVictory<Victory.Landing && impact>=0)
                Burst(Cue.Star,feet+Vector2.up*.08f);
            if(previousVictory<Victory.Wink && t>=Victory.Wink)
                Burst(Cue.Finish,feet+Vector2.up);
            previousVictory=t;

            // The simulated feet stay at the gate. Only the rendered jump leaves the ground.
            float u=Clamp01(t/Victory.Landing);
            float lift=4*1.55f*u*(1-u);
            hero.flipX=false;
            hero.color=Neutral;
            hero.transform.rotation=Quaternion.identity;
            hero.sprite=impact<0?art.bella[5]:t<Victory.Stand?art.victory[0]:
                t<Victory.Wink?art.victory[1]:art.victory[2];
            float size=1.86f;
            if(impact<0) size=1.8f;
            else if(t<Victory.Stand) size-=.19f*(1-SmoothStep(0,1,impact/.13f));
            else
            {
                float sincePose=t-(t<Victory.Wink?Victory.Stand:Victory.Wink);
                size+=.12f*Sin(PI*Clamp01(sincePose/.21f))+.015f*Sin(t*4);
            }
            SetHeight(hero,feet+Vector2.up*lift,size);
            contact.color=Fade(Ink,.82f/(1+lift));
            Place(contact,feet,1.6f,.28f);

            wave.enabled=rim.enabled=glow.enabled=impact>=0 && impact<.88f;
            if(wave.enabled)
            {
                float fade=1-InverseLerp(.48f,.88f,impact);
                float diameter=Max(.2f,radius*2.11f);
                Vector2 origin=feet+Vector2.up*.12f;
                wave.color=Fade(Gold,fade);
                rim.color=Fade(Cream,fade);
                glow.color=Fade(Gold,.78f*fade);
                Place(glow,origin,diameter+3,2.3f);
                Place(wave,origin,diameter,.42f+diameter*.14f);
                Place(rim,origin,diameter*.96f,.33f+diameter*.13f);
            }

            twinkle.enabled=t>=Victory.Wink && t<Victory.Wink+.46f;
            if(twinkle.enabled)
            {
                float phase=(t-Victory.Wink)/.46f;
                twinkle.color=Cream;
                SetHeight(twinkle,feet+new Vector2(.67f,1.29f+phase*.32f),.55f*Sin(phase*PI));
            }
        }

        void DrawBella(float dt,float t)
        {
            if(run.Returning) { hero.enabled=contact.enabled=false; return; }
            stride+=Abs(run.velocity.x)*dt*1.55f;
            bool running=Abs(run.velocity.x)>.3f;
            int frame=run.strike>0?7:run.gliding?6:!run.grounded?5:running?(int)stride%4:4;
            hero.sprite=art.bella[frame];
            hero.flipX=run.direction<0;
            hero.color=run.hurt>.13f?Red:Fade(Neutral,run.immunity>0 && Sin(t*34)<0?.47f:1);
            hero.transform.rotation=Quaternion.Euler(0,0,run.hurt>0?run.direction*18:0);
            float squash=run.landing*1.12f;
            float size=frame==7?1.59f:frame==6?1.66f:1.82f;
            float bob=frame==4?.017f*Sin(4*t):0;
            Place(hero,run.feet,size*Aspect(hero.sprite)*(1+squash),size*(1-squash+bob));
            float floor=-20;
            foreach(var g in run.level.terrain)
                if(g.Supports(run.feet.x) && g.y<=run.feet.y) floor=Max(g.y,floor);
            contact.color=Fade(Ink,.83f/(1+run.feet.y-floor));
            Place(contact,new Vector2(run.feet.x,floor+.01f),1.6f,.28f);
        }
    }
}
