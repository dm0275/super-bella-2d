using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace SuperBella.Tests
{
    // Test inputs only. Each route plays its real scene through the Input System.
    public sealed class LevelRoute
    {
        public string id;
        public float maxSeconds;
        public int minCoins;
        public float[] jumps;
        public Func<float,float> jumpDuration = x => .42f;
        public Func<float,bool> glide = x => false;

        // Keys are paths relative to Assets/Levels and Assets/Scenes, without extensions.
        public static readonly Dictionary<string,LevelRoute> All = new()
        {
            ["SunbellFalls"] = new LevelRoute
            {
                id = "sunbell-01",
                maxSeconds = 28,
                minCoins = 115,
                jumps = new float[] {14,23,29,36,46,55,80,106,133,143,165,176,185,217,227,238},
                jumpDuration = x => x == 80 ? 1.4f : .42f,
                glide = x => x > 200 && x < 211
            }
        };
    }

#if UNITY_EDITOR
    public class LevelCoverageTests
    {
        [Test]
        public void EveryLayoutHasAUniqueSaveAndPlayableRoute()
        {
            var layouts = new List<string>();
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:TextAsset", new[] {"Assets/Levels"}))
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) continue;
                string name = path["Assets/Levels/".Length..^5];
                layouts.Add(name);
                var data = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                var level = JsonUtility.FromJson<Course>(data.text);
                Assert.IsFalse(string.IsNullOrWhiteSpace(level.id), path);
                Assert.IsTrue(ids.Add(level.id), $"{path} shares save ID {level.id} with another level");
                Assert.IsFalse(string.IsNullOrWhiteSpace(level.title), path);
                Assert.AreEqual(3, level.stars.Length, $"{path} needs three Sun Stars");
                Assert.IsTrue(LevelRoute.All.TryGetValue(name, out var route),
                    $"Add a route for {path} in LevelRoutes.cs");
                Assert.AreEqual(route.id, level.id, $"Check the save ID for {path}");
                Assert.Greater(route.maxSeconds, 0, path);
                Assert.Greater(route.minCoins, 0, path);
                Assert.IsTrue(Application.CanStreamedLevelBeLoaded($"Assets/Scenes/{name}.unity"),
                    $"Enable Assets/Scenes/{name}.unity in the Build Settings scene list");
                float previous = level.start;
                foreach (var flag in level.flags)
                {
                    Assert.That(flag.x, Is.GreaterThan(previous).And.LessThan(level.finish),
                        $"{path} has an out-of-order checkpoint at {flag}");
                    Assert.IsTrue(Array.Exists(level.terrain, p => p.Supports(flag.x) && Mathf.Approximately(p.y, flag.y)),
                        $"{path} has an unsupported checkpoint at {flag}");
                    previous = flag.x;
                }
            }
            CollectionAssert.AreEquivalent(layouts, LevelRoute.All.Keys, "Check layout and route names");
        }
    }
#endif
}
