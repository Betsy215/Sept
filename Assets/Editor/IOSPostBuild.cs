#if UNITY_IOS
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

/// <summary>
/// Runs after every iOS export: patches the generated Info.plist and the Xcode project,
/// and adds the second app icon (AddAlternateIcon).
/// Without NSUserTrackingUsageDescription, iOS silently skips the App Tracking
/// Transparency prompt that AdsInitializer requests, and Unity Ads gets no tracking consent.
/// </summary>
public static class IOSPostBuild
{
    private const string TrackingUsageDescription =
        "This lets us show ads that are more relevant to you and keeps the game free.";

    [PostProcessBuild(100)]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target != BuildTarget.iOS) return;

        var plistPath = System.IO.Path.Combine(pathToBuiltProject, "Info.plist");
        var plist = new PlistDocument();
        plist.ReadFromFile(plistPath);

        plist.root.SetString("NSUserTrackingUsageDescription", TrackingUsageDescription);

        // The game only uses standard HTTPS, so it is exempt from export compliance.
        // Answering here keeps TestFlight builds from sitting in "Missing Compliance".
        plist.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);

        plist.WriteToFile(plistPath);
        UnityEngine.Debug.Log("[IOSPostBuild] Added NSUserTrackingUsageDescription and ITSAppUsesNonExemptEncryption to Info.plist");

        // Xcode 26 embeds a Swift back-deployment library inside UnityFramework when the minimum
        // iOS is below 15. App Store validation rejects the upload ("contains disallowed file
        // 'Frameworks'"). Turning off forced Swift library embedding on both targets fixes it.
        var pbxPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
        var proj = new PBXProject();
        proj.ReadFromFile(pbxPath);
        foreach (var guid in new[] { proj.GetUnityFrameworkTargetGuid(), proj.GetUnityMainTargetGuid() })
            proj.SetBuildProperty(guid, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "NO");
        AddAlternateIcon(proj, pathToBuiltProject);
        proj.WriteToFile(pbxPath);
        UnityEngine.Debug.Log("[IOSPostBuild] Set ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES=NO on UnityFramework and Unity-iPhone");
    }

    // A second app icon inside the build (owner, 16 December 2026), for App Store Connect's product page test:
    // Apple can only test an icon that is already in the published binary's asset catalog. The default icon stays
    // the one from Player Settings; the game never switches icons itself. Source: IOSAltIcons/AppIconSky.png in the
    // project root (1024 x 1024, no alpha). Xcode makes every size from the single 1024 picture.
    private const string AltIconName = "AppIconSky";

    private static void AddAlternateIcon(PBXProject proj, string pathToBuiltProject)
    {
        var src = System.IO.Path.GetFullPath(System.IO.Path.Combine(UnityEngine.Application.dataPath, "..", "IOSAltIcons", AltIconName + ".png"));
        if (!System.IO.File.Exists(src))
        {
            UnityEngine.Debug.LogWarning("[IOSPostBuild] No alternate icon at " + src + ": the build has one icon only");
            return;
        }
        var set = System.IO.Path.Combine(pathToBuiltProject, "Unity-iPhone", "Images.xcassets", AltIconName + ".appiconset");
        System.IO.Directory.CreateDirectory(set);
        System.IO.File.Copy(src, System.IO.Path.Combine(set, AltIconName + ".png"), true);
        System.IO.File.WriteAllText(System.IO.Path.Combine(set, "Contents.json"),
            "{\"images\":[{\"filename\":\"" + AltIconName + ".png\",\"idiom\":\"universal\",\"platform\":\"ios\",\"size\":\"1024x1024\"}],\"info\":{\"author\":\"xcode\",\"version\":1}}");
        var main = proj.GetUnityMainTargetGuid();
        proj.SetBuildProperty(main, "ASSETCATALOG_COMPILER_INCLUDE_ALL_APPICON_ASSETS", "YES");
        proj.SetBuildProperty(main, "ASSETCATALOG_COMPILER_ALTERNATE_APPICON_NAMES", AltIconName);
        UnityEngine.Debug.Log("[IOSPostBuild] Added the alternate app icon " + AltIconName + " to Images.xcassets");
    }
}
#endif
