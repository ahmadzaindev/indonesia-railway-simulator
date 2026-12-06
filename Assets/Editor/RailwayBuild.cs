// RailwayBuild.cs — Build APK Indonesia Railway Simulator Tahap 1.
// Pola SimV2Build: password keystore diisi di dalam sesi Editor sebelum build.
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class RailwayBuild
{
    public static void Jalankan()
    {
        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = "unity-debug.keystore";
        PlayerSettings.Android.keystorePass = System.Environment.GetEnvironmentVariable("RAILWAY_KEYSTORE_PASS") ?? "";
        PlayerSettings.Android.keyaliasName = "androiddebugkey";
        PlayerSettings.Android.keyaliasPass = System.Environment.GetEnvironmentVariable("RAILWAY_KEYALIAS_PASS") ?? "";
        Debug.Log("[RailwayBuild] Password keystore diisi di sesi ini (alias androiddebugkey).");

        UnityEditor.Android.AndroidExternalToolsSettings.sdkRootPath = "/home/hatch/workspace/android-sdk";
        UnityEditor.Android.AndroidExternalToolsSettings.ndkRootPath = "/home/hatch/workspace/android-sdk/ndk/27.2.12479018";
        UnityEditor.Android.AndroidExternalToolsSettings.jdkRootPath = "/home/hatch/workspace/jdk-17";

        // 1.2.1: aplikasi langsung masuk Gameplay (scene pertama); MainMenu tetap ada via menu jeda.
        PlayerSettings.bundleVersion = "1.2.1";
        PlayerSettings.Android.bundleVersionCode = 4;

        EditorUserBuildSettings.buildAppBundle = false;
        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Gameplay.unity", "Assets/Scenes/MainMenu.unity" },
            locationPathName = "Builds/Android/IndonesiaRailwaySimulator-Tahap1.2.1.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None,
        };
        var report = BuildPipeline.BuildPlayer(options);
        var s = report.summary;
        Debug.Log("[RailwayBuild] Hasil: " + s.result + " | file: " + s.outputPath
            + " | ukuran: " + s.totalSize + " byte | error: " + s.totalErrors);
        if (s.result != BuildResult.Succeeded)
            Debug.LogError("[RailwayBuild] BUILD GAGAL: " + s.result);
    }
}
