using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace SuperBella
{
    // Short marimba notes over soft plucked bass and a shaker. All PCM is made once.
    public sealed class Soundtrack
    {
        const int Rate=24000;
        readonly Dictionary<Cue,AudioClip> sounds=new();
        readonly AudioSource music,fx;
        readonly AudioClip[] chimes=new AudioClip[3];
        bool victory;
        public bool muted { get; private set; }

        public Soundtrack(GameObject owner)
        {
            music=owner.AddComponent<AudioSource>();
            fx=owner.AddComponent<AudioSource>();
            music.loop=true;
            music.volume=.4f;
            fx.volume=.55f;
            muted=PlayerPrefs.GetInt("Quiet",0)==1;
            music.mute=fx.mute=muted;
            foreach(Cue cue in Enum.GetValues(typeof(Cue))) sounds[cue]=CreateEffect(cue);
            for(int i=0;i<chimes.Length;i++)
            {
                var pcm=new float[Rate/2];
                float hz=i==0?784:i==1?988:1175;
                Note(pcm,0,.44f,hz,.31f);
                Note(pcm,.032f,.45f,hz*2,.12f);
                chimes[i]=Clip("Sun Star "+(i+1),pcm);
            }
            music.clip=Theme();
            music.Play();
        }
        public void Toggle()
        {
            muted=!muted;
            music.mute=fx.mute=muted;
            PlayerPrefs.SetInt("Quiet",muted?1:0);
            PlayerPrefs.Save();
        }
        public void ResetVictory()
        {
            if(!victory) return;
            victory=false;
            fx.Stop();
            music.UnPause();
        }

        public void Reward(int star) => fx.PlayOneShot(chimes[Min(star,chimes.Length-1)]);

        public void Play(Cue sound)
        {
            if(sound==Cue.Finish)
            {
                victory=true;
                music.Pause();
            }
            fx.pitch=sound==Cue.Coin ? UnityEngine.Random.Range(.97f,1.1f) : 1;
            fx.PlayOneShot(sounds[sound],sound==Cue.Land?.32f:1);
        }

        static AudioClip Clip(string name,float[] pcm)
        {
            var clip=AudioClip.Create(name,pcm.Length,1,Rate,false);
            clip.SetData(pcm,0);
            return clip;
        }

        static void Note(float[] pcm, float start,float length,float frequency,
                         float volume,float sweep=0,float noise=0)
        {
            var random=new System.Random((int)frequency);
            float smooth=0;
            for(int j=0;j<(int)(Rate*length);j++)
            {
                int i=(int)(Rate*start)+j;
                if(i>=pcm.Length) break;
                float t=j/(float)Rate;
                float phase=2*PI*t*(frequency+.5f*sweep*t/length);
                float env=Min(1,t*200)*Exp(-5*t/length)*Min(1,(length-t)*200);
                smooth=.62f*smooth+.38f*((float)random.NextDouble()*2-1);
                pcm[i]+=volume*env*Lerp(Sin(phase)+.21f*Sin(2*phase)+.09f*Sin(4*phase),smooth,noise);
            }
        }

        static AudioClip CreateEffect(Cue c)
        {
            if(c==Cue.Finish)
            {
                var music=new float[Rate*3];
                float[] ascent={523,659,784,1046};
                for(int i=0;i<ascent.Length;i++) Note(music,i*.12f,.45f,ascent[i],.32f);
                Note(music,Victory.Landing,.51f,135,.64f,-95,.24f);
                Note(music,Victory.Landing,.62f,523,.24f,550,.53f);
                Note(music,Victory.Stand,.58f,659,.28f);
                Note(music,Victory.Stand+.18f,.49f,784,.29f);
                Note(music,Victory.Stand+.36f,.44f,988,.32f);
                foreach(float hz in new[]{262,392,659,1046})
                    Note(music,Victory.Wink,1.36f,hz,.19f);
                Note(music,Victory.Wink+.11f,.58f,1568,.16f);
                return Clip("Bella's victory",music);
            }
            var p=new float[Rate];
            switch(c)
            {
                case Cue.Coin: Note(p,0,.18f,988,.34f); Note(p,.045f,.19f,1318,.27f); break;
                case Cue.Jump: Note(p,0,.26f,320,.34f,740); break;
                case Cue.Bounce: Note(p,0,.44f,210,.44f,1300); break;
                case Cue.Hurt: case Cue.Fall: Note(p,0,.46f,310,.46f,-270,.27f); break;
                case Cue.Land: case Cue.Punch: Note(p,0,.21f,155,.69f,-100,.74f); break;
                case Cue.Break: case Cue.Hit: Note(p,0,.3f,115,.7f,-80,.45f); Note(p,.02f,.22f,664,.26f,-490); break;
                default:
                    float[] notes={523,659,784};
                    for(int i=0;i<notes.Length;i++)
                        Note(p,i*.072f,.46f,notes[i],.36f);
                    break;
            }
            return Clip(c.ToString(),p);
        }

        static AudioClip Theme()
        {
            const float beat=.24f;
            float[] p=new float[(int)(Rate*beat*128)];
            int[] roots={0,5,9,7,0,5,2,7,9,5,0,7,5,7,0,7};
            int[] tune={12,16,-1,19,21,-1,19,-1,17,-1,16,14,12,-1,-1,-1,
                        9,12,16,-1,14,12,9,-1,7,-1,11,14,19,-1,-1,-1};
            float Hz(int n)=>261.626f*Pow(2,n/12f);
            for(int i=0;i<128;i++)
            {
                int k=i%8, root=roots[i/8];
                float t=beat*i;
                if(k==0||k==3||k==6) Note(p,t,.42f,Hz(root-24+(k==3?7:0)),.26f);
                if(k==2||k==5)
                    foreach(int n in new[]{0,root==9 || root==2?3:4,7})
                        Note(p,t,.26f,Hz(root+n),.066f);
                int m=tune[(i+(i>=64?16:0))%32];
                if(m>=0 && i%64<48) Note(p,t,.37f,Hz(m),.108f);
                Note(p,t,.10f,245,.18f,0,1);
                if(k%2==0) Note(p,t,.28f,100,.16f,-63,.13f);
            }
            return Clip("Sunbell skip",p);
        }
    }
}
