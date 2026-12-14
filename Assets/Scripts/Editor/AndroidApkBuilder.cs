using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace LetterPop
{
    /// <summary>Menu: LetterPop ▸ Build Android APK. Builds every scene in Build Settings to Builds/LetterPop.apk.</summary>
    public static class AndroidApkBuilder
    {
        const string Output = "Builds/LetterPop.apk";
        const string ResultFile = "Builds/build_result.txt";

        [MenuItem("LetterPop/Build Android APK")]
        public static void Build()
        {
            Directory.CreateDirectory("Builds");
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorUserBuildSettings.buildAppBundle = false;

            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = Output,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None,
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            string text = summary.result + " | " + summary.totalSize / (1024 * 1024f) + " MB | " + summary.totalTime + " | errors " + summary.totalErrors + " | " + Path.GetFullPath(Output);
            File.WriteAllText(ResultFile, text);
            Debug.Log("[AndroidApkBuilder] " + text);
        }
    }
}
