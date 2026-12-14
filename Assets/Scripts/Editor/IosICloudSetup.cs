#if UNITY_IOS
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

namespace LetterPop
{
    /// <summary>Adds the iCloud (key-value storage) capability to the Xcode project so cloud save works on iPhone.</summary>
    public static class IosICloudSetup
    {
        [PostProcessBuild(100)]
        public static void OnPostProcessBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            string projectPath = PBXProject.GetPBXProjectPath(path);
            var project = new PBXProject();
            project.ReadFromFile(projectPath);
            var capabilities = new ProjectCapabilityManager(projectPath, "LetterPop.entitlements", null, project.GetUnityMainTargetGuid());
            capabilities.AddiCloud(true, false, false, false, null);
            capabilities.WriteToFile();
        }
    }
}
#endif
