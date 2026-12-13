using UnityEngine;

namespace SuperBella
{
    public static class Palette
    {
        public static readonly Color XboxGreen = new Color32(16,124,48,255);
        public static readonly Color Ink = new Color32(27,24,66,255), Sky = new Color32(83,202,245,255),
            Cream = new Color32(255,250,223,255), Gold = new Color32(255,212,46,255),
            Orange = new Color32(230,94,13,255), Red = new Color32(246,36,62,255),
            Leaf = new Color32(180,232,73,255), Neutral = Color.white;
        public static Color Fade(Color c,float a) { c.a=a; return c; }
    }

    public sealed class Art
    {
        public readonly Sprite[] bella=new Sprite[8], bugs=new Sprite[6], victory=new Sprite[3];
        public readonly Sprite valley, cliff, ledge, gate, tree, bush, flag, coin, heart, star,
            bloom, island, shadow, sparkle, logo, capsule, play, ring;
        public static float Aspect(Sprite s) => s.rect.width/s.rect.height;

        // Sheet coordinates measured from top left. Individual pivots anchor the feet
        // independently of the trailing cape and alternate wing positions.
        static Sprite Cut(Texture2D t, int x, int y, int w, int h, float px=.5f, float py=.5f)
        {
            var s=Sprite.Create(t,new Rect(x,t.height-y-h,w,h),new Vector2(px,py),
                100,0,SpriteMeshType.FullRect);
            s.name=t.name;
            return s;
        }

        public Art()
        {
            Texture2D Sheet(string n) => Resources.Load<Texture2D>("Art/"+n);
            var hero=Sheet("bella");
            for(int i=0;i<4;i++) bella[i]=Cut(hero,443*i,0,443,424,.633f,.021f);
            bella[4]=Cut(hero,0,445,440,442,.615f,.038f);
            bella[5]=Cut(hero,449,438,421,400,.586f,.05f);
            bella[6]=Cut(hero,891,445,439,396,.586f,.05f);
            bella[7]=Cut(hero,1334,465,440,377,.57f,.06f);
            var poses=Sheet("victory");
            victory[0]=Cut(poses,0,0,724,724,.61f,.062f);
            victory[1]=Cut(poses,724,0,724,724,.605f,.045f);
            victory[2]=Cut(poses,1448,0,724,724,.625f,.045f);
            var b=Sheet("bugs");
            for(int i=0;i<2;i++)
            {
                bugs[i*3]=Cut(b,60,75+i*412,480,345,.5f,.03f);
                bugs[i*3+1]=Cut(b,612,9+i*414,485,410,.52f,.03f);
                bugs[i*3+2]=Cut(b,1220,79+i*413,540,343,.5f,.032f);
            }
            var p=Sheet("props");
            gate=Cut(p,0,0,524,493,.5f,.04f);
            tree=Cut(p,525,0,490,492,.5f,.04f);
            bush=Cut(p,1028,0,508,490,.5f,.09f);
            flag=Cut(p,10,508,496,505,.35f,.05f);
            coin=Cut(p,538,540,438,445);
            heart=Cut(p,1024,530,498,457);
            var r=Sheet("relics");
            star=Cut(r,57,75,590,562);
            bloom=Cut(r,729,142,704,454,.5f,.1f);
            island=Cut(r,1488,0,678,724);
            var ground=Sheet("terrain");
            cliff=Cut(ground,8,40,1234,739,.5f,.8f);
            ledge=Cut(ground,60,914,1126,300,.5f,.7f);
            valley=Cut(Sheet("valley"),0,0,1942,809);
            logo=Cut(Sheet("logo"),0,0,1616,973);
            shadow=Shape((x,y)=>Mathf.Pow(Mathf.Max(0,1-x*x-y*y),1.6f));
            sparkle=Shape((x,y)=>Mathf.Clamp01((1-Mathf.Sqrt(Mathf.Abs(x))-Mathf.Sqrt(Mathf.Abs(y)))*12));
            ring=Shape((x,y)=>Mathf.Exp(-Mathf.Abs(x*x+y*y-.90f)*28),size:512);
            capsule=Shape((x,y)=>Mathf.Clamp01((1-x*x-y*y)*40),true);
            play=Shape((x,y)=>x>-.62f && Mathf.Abs(y)<(.87f-x)*.55f?1:0);
        }

        static Sprite Shape(System.Func<float,float,float> alpha, bool sliced=false,int size=96)
        {
            float half=(size-1)*.5f;
            var t=new Texture2D(size,size,TextureFormat.RGBA32,false);
            t.wrapMode=TextureWrapMode.Clamp;
            for (int y=0;y<size;y++)
                for(int x=0;x<size;x++)
                    t.SetPixel(x,y,Palette.Fade(Palette.Neutral,alpha((x-half)/half,(y-half)/half)));
            t.Apply(false,true);
            return Sprite.Create(t,new Rect(0,0,size,size),Vector2.one*.5f,100,0,
                SpriteMeshType.FullRect,sliced?Vector4.one*47:Vector4.zero);
        }
    }
}
