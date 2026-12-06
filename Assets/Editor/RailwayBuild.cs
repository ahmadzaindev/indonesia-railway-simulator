// RailwayBuild.cs — Build APK Indonesia Railway Simulator (Android).
// Public version: keystore credentials are read from environment variables
// (RAILWAY_KEYSTORE_PASS / RAILWAY_KEYALIAS_PASS) so no secrets live in source.
using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class RailwayBuild
{
    public static void Jalankan()
    {
        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = "unity-debug.keystore";
        PlayerSettings.Android.keystorePass = Environment.GetEnvironmentVariable("RAILWAY_KEYSTORE_PASS") ?? "";
        PlayerSettings.Android.keyaliasName = "androiddebugkey";
        PlayerSettings.Android.keyaliasPass = Environment.GetEnvironmentVariable("RAILWAY_KEYALIAS_PASS") ?? "";
        Debug.Log("[RailwayBuild] Keystore configured from environment variables.");

        // Android SDK/NDK/JDK paths are resolved from the local Unity/Hub
        // installation by default; set them in Editor Preferences if needed.

        EditorUserBuildSettings.buildAppBundle = false;
        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/Gameplay.unity" },
            locationPathName = "Builds/Android/IndonesiaRailwaySimulator.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None,
        };
        var report = BuildPipeline.BuildPlayer(options);
        var s = report.summary;
        Debug.Log("[RailwayBuild] Result: " + s.result + " | file: " + s.outputPath
            + " | size: " + s.totalSize + " bytes | errors: " + s.totalErrors);
        if (s.result != BuildResult.Succeeded)
            Debug.LogError("[RailwayBuild] BUILD FAILED: " + s.result);
    }
}
