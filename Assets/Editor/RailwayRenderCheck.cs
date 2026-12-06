// RailwayRenderCheck.cs — Render screenshot asli dari scene untuk bukti visual Tahap 1.
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class RailwayRenderCheck
{
    public static void Jalankan()
    {
        var outDir = Path.Combine(Application.dataPath, "..", "render-check");
        Directory.CreateDirectory(outDir);

        // --- Gameplay (render bukti pada tier Ultra Realistic) ---
        EditorSceneManager.OpenScene("Assets/Scenes/Gameplay.unity");
        GraphicsSettingsManager.Terapkan(3);
        Debug.Log("[RenderCheck] Tier render bukti: Ultra Realistic (3).");
        var kereta = Object.FindFirstObjectByType<TrainController>();
        var perlintasan = Object.FindFirstObjectByType<CrossingController>();
        if (kereta != null) { kereta.PosisikanUntukFoto(16f); kereta.AuditRel(); }
        if (perlintasan != null)
        {
            // turunkan palang untuk foto (atur langsung porosnya)
            foreach (var p in perlintasan.porosPalang)
                if (p != null) p.localRotation = Quaternion.Euler(0f, 0f, 0f);
        }

        AmbilFoto(outDir, "01-perlintasan-kereta-datang",
            new Vector3(9.5f, 2.4f, -13f), new Vector3(4f, 1.8f, -2.3f));
        WaktuHariManager.Terapkan(true);
        AmbilFoto(outDir, "09-sunset-perlintasan",
            new Vector3(12f, 2.6f, -14f), new Vector3(0f, 1.6f, -2.3f));
        WaktuHariManager.Terapkan(false);
        AmbilFoto(outDir, "02-pos-penjaga",
            new Vector3(2.2f, 1.7f, -3.4f), new Vector3(7.5f, 1.5f, -7.5f));
        AmbilFoto(outDir, "03-dalam-pos-panel",
            new Vector3(7.6f, 1.6f, -5.9f), new Vector3(8.4f, 0.9f, -8.2f));
        AmbilFoto(outDir, "04-pemandangan-atas",
            new Vector3(-30f, 24f, -30f), new Vector3(4f, 0f, 2f));
        AmbilFoto(outDir, "05-lokomotif-cc201",
            new Vector3(22f, 2.2f, -9.5f), new Vector3(14f, 2.0f, -2.3f));
        AmbilFoto(outDir, "08-bogie-lurus-di-rel",
            new Vector3(9.5f, 1.1f, -6.2f), new Vector3(10.9f, 0.75f, -2.3f));
        AmbilFoto(outDir, "06-penjaga-di-perlintasan",
            new Vector3(1.5f, 1.8f, -8.5f), new Vector3(5.4f, 1.1f, -4.8f));
        AmbilFoto(outDir, "10-cc201-dekat",
            new Vector3(26f, 2.6f, -8.5f), new Vector3(20f, 2.2f, -2.3f));
        AmbilFoto(outDir, "11-pos-penjaga-dekat",
            new Vector3(3.4f, 1.9f, -4.6f), new Vector3(7.5f, 1.7f, -7.5f));

        // --- MainMenu ---
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        var keretaMenu = Object.FindFirstObjectByType<TrainController>();
        if (keretaMenu != null) { keretaMenu.PosisikanUntukFoto(30f); keretaMenu.AuditRel(); }
        WaktuHariManager.Terapkan(true); // latar menu senja
        AmbilFoto(outDir, "07-menu-latar-perlintasan",
            new Vector3(18f, 8f, -20f), new Vector3(0f, 1.5f, 0f));

        Debug.Log("[RenderCheck] SELESAI: screenshot di " + outDir);
    }

    static void AmbilFoto(string outDir, string nama, Vector3 pos, Vector3 lihat)
    {
        var camGo = new GameObject("RenderCheckCam");
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 60f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 600f;
        var data = camGo.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
        data.renderPostProcessing = true;
        data.antialiasing = UnityEngine.Rendering.Universal.AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        int w = 1280, h = 720;
        var rt = new RenderTexture(w, h, 24);
        cam.transform.position = pos;
        cam.transform.LookAt(lihat);
        cam.targetTexture = rt;
        cam.Render(); // pemanasan: render pertama URP di batchmode bisa gelap (shadow/ambient belum siap)
        cam.Render();
        cam.targetTexture = null;
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        RenderTexture.active = null;
        File.WriteAllBytes(Path.Combine(outDir, nama + ".png"), tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(camGo);
        Debug.Log("[RenderCheck] " + nama + ".png");
    }
}
