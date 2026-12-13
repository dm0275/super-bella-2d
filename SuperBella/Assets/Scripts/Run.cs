using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static SuperBella.Course;

namespace SuperBella
{
    public struct Command
    {
        public float move;
        public bool jump, held, punch;
    }

    public enum Cue { Jump, Land, Punch, Hit, Break, Hurt, Bounce, Fall, Flag, Coin, Star, Heart, Finish }

    // One deterministic simulation for the player, the level and the editor replay tests.
    // Positions refer to the middle of each character's feet, in world units.
    public sealed class Run
    {
        public const float Step=1f/120, Speed=9.4f, Gravity=39, JumpSpeed=15;
        public readonly Course level;
        public readonly Pickup[] items;
        public readonly Bug[] bugs;
        public readonly int totalCoins;
        public event Action<Cue,Vector2> Effect;
        public Vector2 feet, velocity;
        public int direction=1, health=3, checkpoint, coins, stars, losses, defeats;
        public bool grounded=true, gliding, finished;
        public float time, strike, immunity, hurt, landing, flowerTime;
        float grace, buffer, cooldown, hitStop, respawn;
        public bool Returning => respawn>0;
        public Vector2 Spawn => checkpoint==0 ? new Vector2(level.start,level.terrain[0].y) : level.flags[checkpoint-1];

        public class Bug
        {
            public Patrol path;
            public Vector2 feet;
            public float stun;
            public int hp, facing=-1;
            public bool Flying => path.type=="wasp";
            public bool Tank => path.type=="scarab";
            public float Height => Tank ? 1.17f : .86f;
            public Bug(Patrol p)
            {
                path=p;
                feet=new Vector2(p.right,p.y);
                hp=Tank?2:1;
            }
            public void Move(float t)
            {
                stun=Max(0,stun-Step);
                if(hp==0 || stun>0) return;
                float speed=Flying?3.7f:Tank?1.65f:2.5f;
                feet.x=Clamp(feet.x+speed*facing*Step,path.left,path.right);
                if(feet.x<=path.left || feet.x>=path.right) facing=-facing;
                if(Flying) feet.y=path.y+.65f*Sin(t*3.5f+path.left);
            }
        }

        public Run(Course course)
        {
            level=course;
            feet=Spawn;
            items=course.PlaceItems();
            totalCoins=items.Length-course.stars.Length-course.hearts.Length;
            bugs=Array.ConvertAll(course.bugs,p=>new Bug(p));
        }
        void Emit(Cue cue, Vector2 at) => Effect?.Invoke(cue,at);

        public void Tick(Command cmd)
        {
            if(finished) return;
            time+=Step;
            if(Returning)
            {
                respawn-=Step;
                if(!Returning)
                {
                    feet=Spawn;
                    velocity=Vector2.zero;
                    grounded=true;
                    immunity=1.6f;
                    health=3;
                    direction=1;
                    hurt=strike=cooldown=buffer=grace=0;
                }
                return;
            }
            if(cmd.jump) buffer=.13f;
            if(hitStop>0) { hitStop-=Step; return; }
            strike=Max(0,strike-Step);
            cooldown-=Step;
            hurt=Max(0,hurt-Step);
            immunity=Max(0,immunity-Step);
            landing=Max(0,landing-Step);
            flowerTime=Max(0,flowerTime-Step);
            grace=grounded?.105f:grace-Step;

            if(hurt<=0)
            {
                if(Abs(cmd.move)>.1f && strike<=0) direction=cmd.move>0?1:-1;
                float acceleration=grounded ? (cmd.move==0?82:61) : 43;
                velocity.x=MoveTowards(velocity.x,cmd.move*Speed,acceleration*Step);
                if(buffer>0 && grace>0)
                {
                    velocity.y=JumpSpeed;
                    grounded=false;
                    grace=buffer=landing=0;
                    Emit(Cue.Jump,feet);
                }
                if(cmd.punch && cooldown<=0)
                {
                    strike=.21f;
                    cooldown=.32f;
                    Emit(Cue.Punch,feet+new Vector2(direction*.96f,.7f));
                }
            }
            buffer-=Step;

            float previous=feet.y, oldX=feet.x;
            if(!cmd.held && velocity.y>6.8f && flowerTime<=0 && hurt<=0) velocity.y=6.8f;
            gliding=cmd.held && velocity.y<0 && !grounded && hurt<=0;
            velocity.y=Max(gliding?-3.1f:-24,velocity.y-Gravity*Step);
            feet+=velocity*Step;
            feet.x=Clamp(feet.x,level.start-2,level.finish);
            bool wasGrounded=grounded;
            grounded=false;
            // Keep the sides of full cliffs solid on a missed jump. Floating ledges
            // can be crossed from below. Sweep down to find the highest landing.
            foreach(var floor in level.terrain)
            {
                if(!floor.ledge && previous<floor.y)
                {
                    if(oldX<floor.x && feet.x>=floor.x) feet.x=floor.x-.01f;
                    if(oldX>floor.End && feet.x<=floor.End) feet.x=floor.End+.01f;
                }
                if(floor.Supports(feet.x) && previous>=floor.y && feet.y<=floor.y && velocity.y<=0)
                {
                    if(!wasGrounded && velocity.y< -2) { landing=.115f; Emit(Cue.Land,feet); }
                    feet.y=floor.y;
                    grounded=true;
                    gliding=false;
                    velocity.y=0;
                }
            }

            if(feet.y < -5) { LoseLife(); return; }
            foreach(var flower in level.flowers)
                if(Abs(feet.x-flower.x)<.72f && feet.y>=flower.y-.05f && feet.y<flower.y+.48f && velocity.y<=0)
                {
                    velocity.y=21;
                    grounded=gliding=false;
                    grace=0;
                    flowerTime=.58f;
                    Emit(Cue.Bounce,flower);
                }

            foreach(var bug in bugs)
            {
                bug.Move(time);
                if(bug.hp>0 && bug.stun<=0) Collide(bug,previous);
                if(Returning) return;
            }

            for(int i=0; i<items.Length; ++i)
            {
                ref Pickup item=ref items[i];
                if(item.taken) continue;
                Vector2 d=item.point-feet;
                if(Abs(d.x)>.68f || d.y<-.33f || d.y>1.65f) continue;
                if(item.type==Item.Heart)
                {
                    if(health==3) continue;
                    ++health;
                    Emit(Cue.Heart,item.point);
                }
                else if(item.type==Item.Star) { ++stars; Emit(Cue.Star,item.point); }
                else { ++coins; Emit(Cue.Coin,item.point); }
                item.taken=true;
            }
            if(checkpoint<level.flags.Length && feet.x>=level.flags[checkpoint].x)
            {
                Emit(Cue.Flag,level.flags[checkpoint++]);
                health=3;
            }
            if(feet.x>=level.finish && grounded)
            {
                velocity=Vector2.zero;
                strike=hurt=immunity=landing=0;
                finished=true;
                Emit(Cue.Finish,feet+Vector2.up);
            }
        }

        void Collide(Bug bug,float previous)
        {
            Vector2 d=bug.feet-feet;
            float top=bug.feet.y+bug.Height;
            if(d.y>1.36f || feet.y>top+.08f) return;
            bool close=Abs(d.x)<(bug.Tank?.88f:.71f);
            bool stomp=close && previous>top-.26f && velocity.y<0;
            bool punch=strike>0 && d.x*direction>=-.18f && d.x*direction<1.68f;
            if(stomp || punch)
            {
                if(stomp) { velocity.y=12; grounded=gliding=false; grace=0; }
                bug.stun=.48f;
                hitStop=.045f;
                if(--bug.hp==0) ++defeats;
                Emit(bug.hp==0?Cue.Break:Cue.Hit,bug.feet+Vector2.up*.55f);
            }
            else if(close && immunity<=0)
            {
                hurt=.2f;
                strike=0;
                immunity=1.5f;
                velocity=new Vector2(d.x>=0?-5:5,7);
                grounded=false;
                hitStop=.065f;
                Emit(Cue.Hurt,feet+Vector2.up);
                if(--health==0) LoseLife();
            }
        }

        void LoseLife()
        {
            ++losses;
            respawn=.53f;
            Emit(Cue.Fall,feet);
        }
    }
}
