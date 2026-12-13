using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SuperBella
{
    public static class PilotBuild
    {
        public const string Scene="Assets/Scenes/SunbellFalls.unity";

        [MenuItem("Super Bella/Build Mac pilot")]
        public static void Mac()
        {
            CourseChecks.Verify();
            var report=BuildPipeline.BuildPlayer(new[]{Scene},"Builds/Super Bella.app",
                BuildTarget.StandaloneOSX,BuildOptions.None);
            if(report.summary.result!=BuildResult.Succeeded)
                throw new Exception($"Build failed with {report.summary.totalErrors} errors");
        }
    }
}
