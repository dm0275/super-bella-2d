using System;
using System.Collections.Generic;
using UnityEngine;

namespace SuperBella
{
    [Serializable] public class Course
    {
        public string id, title;
        public float start, finish;
        public Platform[] terrain;
        public Patrol[] bugs;
        public Trail[] trails;
        public Vector2[] stars, flags, flowers, hearts;
        public Hint[] hints;

        [Serializable] public struct Platform
        {
            public float x, y, width;
            public bool ledge;
            public float End => x+width;
            public bool Supports(float px) => px >= x-.23f && px <= End+.23f;
        }

        [Serializable] public struct Patrol
        {
            public string type;
            public float left, right, y;
        }
        [Serializable] public struct Trail
        {
            public float x, y, step, rise, arc;
            public int count;
        }
        [Serializable] public struct Hint
        {
            public float x, end;
            public string keys, pad;
        }

        public enum Item { Coin, Star, Heart }
        public struct Pickup
        {
            public Vector2 point;
            public Item type;
            public bool taken;
        }

        public Pickup[] PlaceItems()
        {
            var items = new List<Pickup>();
            foreach (var line in trails)
                for (int i=0; i<line.count; ++i)
                {
                    float t = i / (float)Math.Max(1,line.count-1);
                    items.Add(new Pickup { point = new Vector2(line.x+i*line.step,
                        line.y + t*line.rise + line.arc*4*t*(1-t)) });
                }
            foreach (var p in stars) items.Add(new Pickup { point=p, type=Item.Star });
            foreach (var p in hearts) items.Add(new Pickup { point=p, type=Item.Heart });
            return items.ToArray();
        }
    }
}
