// Xcode 27 (iOS 27 SDK, needed for uploads from April 2027) builds only iOS 15 and newer, but some ad pods still
// declare iOS 12 or 13 (IronSourceAdQualitySDK, UnityAds, UnityCoherenceLib), so the archive failed with
// "IPHONEOS_DEPLOYMENT_TARGET is set to 12.0, but the range of supported deployment target versions is 15.0 to 27.2.x"
// (7 December 2026, first Unity 6 + Xcode 27 build). The Mobile Dependency Resolver writes the Podfile at post-build
// step 40 and runs pod install at step 50; this adds a post_install block in between that sets every pod to iOS 15.
#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;

public static class PodfileIos15
{
    const string Marker = "# FoodTruckCafe: every pod to iOS 15";

    [PostProcessBuild(45)]
    public static void OnPostProcessBuild(BuildTarget target, string path)
    {
        if (target != BuildTarget.iOS) return;
        var podfile = Path.Combine(path, "Podfile");
        if (!File.Exists(podfile)) return;
        var text = File.ReadAllText(podfile);
        if (text.Contains(Marker) || text.Contains("post_install")) return;
        File.AppendAllText(podfile, "\n" + Marker + "\npost_install do |installer|\n  installer.pods_project.targets.each do |t|\n" +
            "    t.build_configurations.each do |c|\n      c.build_settings['IPHONEOS_DEPLOYMENT_TARGET'] = '15.0'\n    end\n  end\nend\n");
    }
}
#endif
