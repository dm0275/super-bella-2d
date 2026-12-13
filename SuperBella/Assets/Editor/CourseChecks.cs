using System;
using UnityEditor;
using UnityEngine;

namespace SuperBella
{
    public static class CourseChecks
    {
        static void Check(bool condition, string message)
        {
            if(!condition) throw new Exception(message);
        }

        [MenuItem("Super Bella/Verify Sunbell Falls")]
        public static void Verify()
        {
            var data=AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Levels/SunbellFalls.json");
            var course=JsonUtility.FromJson<Course>(data.text);
            var pilot=new Run(course);
            Check(pilot.totalCoins==145 && course.stars.Length==3,"Update the benchmark if the intended pickup count changed.");
            Check(pilot.grounded && pilot.health==3 && pilot.time==0,"Invalid fresh run");
            var jump=new Command { jump=true, held=true, move=1 };
            pilot.Tick(jump);
            for(int i=0;i<90;i++) pilot.Tick(new Command { held=true,move=1 });
            Check(pilot.gliding && pilot.feet.y>1,"Cape failed");
            pilot=new Run(course);
            for(int i=0;i<200;i++) pilot.Tick(new Command{move=1});
            Check(pilot.health==2,"Contact damage or invulnerability failed");
            pilot=new Run(course);
            pilot.feet=new Vector2(12.95f,1.02f);
            pilot.velocity=Vector2.down*4;
            pilot.grounded=false;
            for(int i=0;i<6;i++) pilot.Tick(default);
            Check(pilot.defeats==1 && pilot.velocity.y>0,"Stomp failed");
            pilot=new Run(course);
            foreach(var flag in course.flags)
            {
                pilot.feet=flag;
                pilot.Tick(default);
                pilot.feet=Vector2.down*6;
                for(int i=0;i<70;i++) pilot.Tick(default);
                Check(Vector2.Distance(pilot.feet,flag)<.01f && pilot.health==3,"Checkpoint recovery failed");
            }

            // A late jump after stepping off a ledge, then a buffered jump just before landing.
            pilot=new Run(course);
            pilot.feet=new Vector2(16.21f,0);
            pilot.velocity=Vector2.right*Run.Speed;
            for(int i=0;i<8;i++) pilot.Tick(new Command { move=1 });
            Check(!pilot.grounded,"Test did not leave the platform");
            pilot.Tick(jump);
            Check(pilot.velocity.y>14,"Late jump failed");
            pilot=new Run(course);
            pilot.feet=new Vector2(0,.25f);
            pilot.grounded=false;
            pilot.velocity=Vector2.down*5;
            pilot.Tick(jump);
            for(int i=0;i<13;i++) pilot.Tick(new Command { held=true });
            Check(pilot.velocity.y>10,"Buffered jump failed");
            pilot=new Run(course);
            var tank=Array.Find(pilot.bugs,b=>b.Tank);
            pilot.feet=tank.feet-Vector2.right*1.15f;
            pilot.Tick(new Command { punch=true });
            Check(tank.hp==1,"First scarab hit");
            for(int i=0;i<63;i++) pilot.Tick(default);
            pilot.Tick(new Command { punch=true });
            Check(tank.hp==0 && pilot.health==3,"Second scarab hit");

            // One continuous speed route from spawn, using only movement, timed jump and punch inputs.
            float[] jumps={14,23,29,36,46,55,80,106,133,143,165,176,185,217,227,238};
            pilot=new Run(course);
            int next=0;
            float holdUntil=0;
            bool held=false;
            for(int i=0;i<120*45 && !pilot.finished;i++)
            {
                bool takeOff=next<jumps.Length && pilot.feet.x>=jumps[next] && pilot.grounded;
                if(takeOff)
                {
                    holdUntil=pilot.time+(jumps[next]==80?1.4f:.42f);
                    next++;
                }
                bool hold=pilot.time<holdUntil || (pilot.feet.x>200 && pilot.feet.x<211);
                pilot.Tick(new Command { move=1,jump=hold && !held,held=hold,punch=i%40==0 });
                held=hold;
                Check(pilot.losses==0,$"Missed platform at {pilot.feet}, jump {next}");
            }
            Check(pilot.finished && pilot.checkpoint==course.flags.Length,"Route incomplete at "+pilot.feet);
            Check(pilot.coins>=115 && pilot.time<28,"Speed route outside the pilot budget");
            Check(pilot.stars==3,"Missed a star. Collected "+pilot.stars);
            Debug.Log($"Pilot passed in {pilot.time:F2}s with {pilot.coins} coins, {pilot.stars} stars and {pilot.defeats} bugs defeated.");
        }
    }
}
