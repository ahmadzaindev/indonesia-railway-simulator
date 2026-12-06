// GraphicsSettingsManager.cs — Preset grafis Rendah/Sedang/Tinggi (Tahap 1.1 Realistic Graphics).
// URP: MSAA, bayangan lembut + cascade, HDR, render scale, dan bobot post-processing per tier.
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class GraphicsSettingsManager
{
    public const string KunciPreset = "GrafikPreset"; // 0 Rendah, 1 Sedang, 2 Tinggi, 3 Ultra Realistic
    public const string KunciResolusiDinamis = "ResolusiDinamis"; // 1 aktif (bawaan), 0 mati
    public static bool ResolusiDinamisAktif => PlayerPrefs.GetInt(KunciResolusiDinamis, 1) == 1;

    public static void AturResolusiDinamis(bool aktif)
    {
        PlayerPrefs.SetInt(KunciResolusiDinamis, aktif ? 1 : 0);
        PlayerPrefs.Save();
        Terapkan(PresetTersimpan);
    }
    public static readonly string[] NamaPreset = { "Rendah", "Sedang", "Tinggi", "Ultra Realistic" };

    public static int PresetTersimpan => PlayerPrefs.GetInt(KunciPreset, 1);

    public static void Terapkan(int preset)
    {
        preset = Mathf.Clamp(preset, 0, 3);
        PlayerPrefs.SetInt(KunciPreset, preset);
        PlayerPrefs.Save();

        var urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

        switch (preset)
        {
            case 0: // Rendah — paling ringan
                QualitySettings.shadows = UnityEngine.ShadowQuality.Disable;
                QualitySettings.shadowDistance = 0f;
                QualitySettings.globalTextureMipmapLimit = 1;
                QualitySettings.antiAliasing = 0;
                Application.targetFrameRate = 30;
                if (urp != null)
                {
                    urp.renderScale = 0.7f;
                    urp.msaaSampleCount = 1;
                    urp.shadowDistance = 0f;
                    urp.shadowCascadeCount = 1;
                    urp.mainLightShadowmapResolution = 512;
                    urp.additionalLightsShadowmapResolution = 256;
                    urp.supportsHDR = false;
                    urp.upscalingFilter = UpscalingFilterSelection.FSR;
                    urp.fsrOverrideSharpness = true; urp.fsrSharpness = 0.8f;
                }
                TerapkanResolusiDinamisKamera();
                AturBobotVolume(0.35f);
                AturSSAO(false, kualitasTinggi: false);
                AturProbe(64);
                AturVegetasiEkstra(false);
                AturResolusi(854, 480);
                break;
            case 1: // Sedang — target lancar 30 FPS di vivo Y05, tetap realistis
                QualitySettings.shadows = UnityEngine.ShadowQuality.All;
                QualitySettings.shadowDistance = 65f;
                QualitySettings.shadowResolution = UnityEngine.ShadowResolution.Medium;
                QualitySettings.globalTextureMipmapLimit = 0;
                QualitySettings.antiAliasing = 2;
                Application.targetFrameRate = 30;
                if (urp != null)
                {
                    urp.renderScale = 0.85f;
                    urp.msaaSampleCount = 2;
                    urp.shadowDistance = 65f;
                    urp.shadowCascadeCount = 2;
                    urp.mainLightShadowmapResolution = 1024;
                    urp.additionalLightsShadowmapResolution = 512;
                    urp.supportsHDR = true;
                    urp.upscalingFilter = UpscalingFilterSelection.FSR;
                    urp.fsrOverrideSharpness = true; urp.fsrSharpness = 0.6f;
                }
                TerapkanResolusiDinamisKamera();
                AturBobotVolume(0.85f);
                AturSSAO(true, kualitasTinggi: false);
                AturProbe(128);
                AturVegetasiEkstra(false);
                AturResolusi(1280, 720);
                break;

            case 3: // Ultra Realistic — realisme maksimal (perintah Ahmad 11:01: HP tidak masalah, tetap dibuatkan)
                QualitySettings.shadows = UnityEngine.ShadowQuality.All;
                QualitySettings.shadowDistance = 180f;
                QualitySettings.shadowResolution = UnityEngine.ShadowResolution.VeryHigh;
                QualitySettings.globalTextureMipmapLimit = 0;
                QualitySettings.antiAliasing = 4;
                Application.targetFrameRate = 60;
                if (urp != null)
                {
                    urp.renderScale = 1f;
                    urp.msaaSampleCount = 4;
                    urp.shadowDistance = 180f;
                    urp.shadowCascadeCount = 4;
                    urp.mainLightShadowmapResolution = 4096;
                    urp.additionalLightsShadowmapResolution = 2048;
                    urp.supportsHDR = true;
                    urp.upscalingFilter = UpscalingFilterSelection.Auto;
                }
                TerapkanResolusiDinamisKamera();
                AturBobotVolume(1f);
                AturSSAO(true, kualitasTinggi: true);
                AturProbe(256);
                AturVegetasiEkstra(true);
                AturResolusi(1920, 1080);
                break;
            default: // Tinggi — sangat realistis
                QualitySettings.shadows = UnityEngine.ShadowQuality.All;
                QualitySettings.shadowDistance = 110f;
                QualitySettings.shadowResolution = UnityEngine.ShadowResolution.High;
                QualitySettings.globalTextureMipmapLimit = 0;
                QualitySettings.antiAliasing = 4;
                Application.targetFrameRate = 60;
                if (urp != null)
                {
                    urp.renderScale = 1f;
                    urp.msaaSampleCount = 4;
                    urp.shadowDistance = 110f;
                    urp.shadowCascadeCount = 4;
                    urp.mainLightShadowmapResolution = 2048;
                    urp.additionalLightsShadowmapResolution = 1024;
                    urp.supportsHDR = true;
                    urp.upscalingFilter = UpscalingFilterSelection.Auto;
                }
                TerapkanResolusiDinamisKamera();
                AturBobotVolume(1f);
                AturSSAO(true, kualitasTinggi: true);
                AturProbe(192);
                AturVegetasiEkstra(true);
                AturResolusi(1600, 900);
                break;
        }
        Debug.Log("[Grafik] Preset diterapkan: " + NamaPreset[preset]);
    }

    // Resolusi dinamis GPU gratis URP: kamera boleh menurunkan resolusi render saat GPU berat,
    // lalu di-upscale FSR (Rendah/Sedang) agar tetap lancar di vivo Y05.
    static void TerapkanResolusiDinamisKamera()
    {
        bool aktif = ResolusiDinamisAktif;
        foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            cam.allowDynamicResolution = aktif;
            cam.useOcclusionCulling = true;
        }
        Debug.Log("[GPU] Resolusi dinamis: " + (aktif ? "AKTIF (FSR upscale)" : "mati"));
    }

    static void AturBobotVolume(float bobot)
    {
        var volume = Object.FindFirstObjectByType<Volume>();
        if (volume != null) volume.weight = bobot;
    }

    // SSAO: mati di Rendah; Sedang medium; Tinggi/Ultra kualitas tinggi (12 sampel, normal High, blur bilateral).
    static void AturSSAO(bool aktif, bool kualitasTinggi)
    {
        var urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (urp == null) return;
        var prop = typeof(UniversalRenderPipelineAsset).GetProperty("scriptableRendererData",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var data = prop != null ? prop.GetValue(urp) as ScriptableRendererData : null;
        if (data == null) return;
        foreach (var fitur in data.rendererFeatures)
        {
            if (fitur == null || fitur.GetType().Name != "ScreenSpaceAmbientOcclusion") continue;
            fitur.SetActive(aktif);
            if (!aktif) continue;
            var fSet = fitur.GetType().GetField("m_Settings",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var set = fSet != null ? fSet.GetValue(fitur) : null;
            if (set == null) continue;
            var tSet = set.GetType();
            void AturEnum(string nama, int nilai)
            {
                var f = tSet.GetField(nama, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (f != null) f.SetValue(set, System.Enum.ToObject(f.FieldType, nilai));
            }
            void AturFloat(string nama, float nilai)
            {
                var f = tSet.GetField(nama, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (f != null) f.SetValue(set, nilai);
            }
            // AOSampleOption: High=0 (12), Medium=1 (8), Low=2 (4). NormalQuality: Low=0, Medium=1, High=2.
            AturEnum("Samples", kualitasTinggi ? 0 : 1);
            AturEnum("NormalSamples", kualitasTinggi ? 2 : 1);
            AturEnum("BlurQuality", 0);
            AturFloat("Intensity", kualitasTinggi ? 3.4f : 2.6f);
            AturFloat("Radius", 0.04f);
            AturFloat("DirectLightingStrength", 0.25f);
        }
    }

    // Resolusi reflection probe per tier (Ultra 256) + render ulang.
    static void AturProbe(int resolusi)
    {
        foreach (var probe in Object.FindObjectsByType<ReflectionProbe>(FindObjectsSortMode.None))
        {
            probe.resolution = resolusi;
            probe.RenderProbe();
        }
    }

    // Vegetasi ekstra (rumput bilah rapat + pohon alpha tambahan) hanya di Tinggi/Ultra.
    static void AturVegetasiEkstra(bool tampil)
    {
        var ekstra = GameObject.Find("VegetasiEkstra");
        if (ekstra != null) ekstra.SetActive(tampil);
    }

    static void AturResolusi(int lebar, int tinggi)
    {
        float rasio = (float)Screen.width / Mathf.Max(1, Screen.height);
        int w = Mathf.Min(lebar, Screen.currentResolution.width);
        int h = Mathf.RoundToInt(w / rasio);
        if (h > tinggi) { h = tinggi; w = Mathf.RoundToInt(h * rasio); }
        Screen.SetResolution(w, h, FullScreenMode.FullScreenWindow);
    }
}
