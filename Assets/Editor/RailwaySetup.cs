// RailwaySetup.cs — Setup INDONESIA RAILWAY SIMULATOR Tahap 1 (Fondasi) dari nol.
// Jalankan: run-unity.sh -batchmode -nographics -projectPath <proyek> -executeMethod RailwaySetup.Jalankan -quit -logFile setup.log
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class RailwaySetup
{
    static Font FontBawaan => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    public static void Jalankan()
    {
        Debug.Log("[Railway] Mulai setup Tahap 1.");
        Directory.CreateDirectory("Assets/Scenes");
        AturProyek();
        RailwayWorld.BuatTeksturDanMaterial();
        BuatSceneGameplay();
        BuatSceneMenu();
        // 1.2.1: Gameplay scene pertama — aplikasi langsung masuk permainan.
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/Gameplay.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
        };
        AssetDatabase.SaveAssets();
        Debug.Log("[Railway] Setup SELESAI. Scene: MainMenu + Gameplay.");
    }

    static void AturProyek()
    {
        PlayerSettings.productName = "Indonesia Railway Simulator — AHMAD ZAIN";
        PlayerSettings.companyName = "AHMAD ZAIN";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "id.zain.railwaysimulator");
        PlayerSettings.bundleVersion = "1.2.1";
        PlayerSettings.Android.bundleVersionCode = 4;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel35;
        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = "unity-debug.keystore";
        PlayerSettings.Android.keyaliasName = "androiddebugkey";
        PlayerSettings.SplashScreen.show = false;

        var rp = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        if (rp != null)
        {
            GraphicsSettings.defaultRenderPipeline = rp;
            if (rp is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset urp)
            {
                urp.msaaSampleCount = 2;
                urp.renderScale = 0.85f;
                urp.shadowDistance = 65f;
                urp.shadowCascadeCount = 2;
                urp.mainLightShadowmapResolution = 1024;
                urp.additionalLightsShadowmapResolution = 512;
                // URP 17: supportsSoftShadows internal-set — set lewat SerializedObject.
                var soUrp = new SerializedObject(urp);
                var pSoft = soUrp.FindProperty("m_SoftShadowsSupported");
                if (pSoft != null) { pSoft.boolValue = true; soUrp.ApplyModifiedPropertiesWithoutUndo(); }
                urp.supportsHDR = true;
                // Optimasi GPU gratis URP (perintah Ahmad 10:46): SRP Batcher + GPU Resident Drawer
                // (BatchRendererGroup + occlusion culling GPU) + upscale FSR bawaan.
                urp.useSRPBatcher = true;
                urp.gpuResidentDrawerMode = UnityEngine.Rendering.GPUResidentDrawerMode.InstancedDrawing;
                urp.gpuResidentDrawerEnableOcclusionCullingInCameras = true;
                urp.upscalingFilter = UnityEngine.Rendering.Universal.UpscalingFilterSelection.FSR;
                urp.fsrOverrideSharpness = true; urp.fsrSharpness = 0.6f;
                EditorUtility.SetDirty(urp);
                Debug.Log("[GPU] SRP Batcher AKTIF, GPU Resident Drawer InstancedDrawing + occlusion culling GPU, upscale FSR.");
            }
            Debug.Log("[Railway] Default RP = " + rp.name);
            // SSAO (ambient occlusion layar) pada renderer mobile; dimatikan di tier Rendah oleh GraphicsSettingsManager.
            var rendererData = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRendererData>("Assets/Settings/Mobile_Renderer.asset");
            if (rendererData != null)
            {
                bool adaSSAO = false;
                foreach (var f in rendererData.rendererFeatures)
                    if (f != null && f.GetType().Name == "ScreenSpaceAmbientOcclusion") adaSSAO = true;
                if (!adaSSAO)
                {
                    var ssao = ScriptableObject.CreateInstance<UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion>();
                    ssao.name = "SSAO";
                    AssetDatabase.AddObjectToAsset(ssao, rendererData);
                    rendererData.rendererFeatures.Add(ssao);
                    var soSSAO = new SerializedObject(ssao);
                    var pSamples = soSSAO.FindProperty("m_Settings.Samples");
                    if (pSamples != null) pSamples.enumValueIndex = 0; // High (12 sampel)
                    var pNormal = soSSAO.FindProperty("m_Settings.NormalSamples");
                    if (pNormal != null) pNormal.enumValueIndex = 2; // High
                    var pIntens = soSSAO.FindProperty("m_Settings.Intensity");
                    if (pIntens != null) pIntens.floatValue = 3.2f;
                    var pRadius = soSSAO.FindProperty("m_Settings.Radius");
                    if (pRadius != null) pRadius.floatValue = 0.04f;
                    var pBlur = soSSAO.FindProperty("m_Settings.BlurQuality");
                    if (pBlur != null) pBlur.enumValueIndex = 0; // High bilateral
                    soSSAO.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(rendererData);
                    AssetDatabase.SaveAssets();
                    Debug.Log("[Railway] Fitur SSAO ditambahkan ke Mobile_Renderer.");
                }
            }
        }
        else Debug.LogWarning("[Railway] Mobile_RPAsset tidak ditemukan.");

        // ikon aplikasi
        const string ikonPath = "Assets/_Icons/icon-railway.png";
        var imp = AssetImporter.GetAtPath(ikonPath) as TextureImporter;
        if (imp != null)
        {
            imp.textureType = TextureImporterType.Default;
            imp.mipmapEnabled = true;
            imp.SaveAndReimport();
        }
        var ikon = AssetDatabase.LoadAssetAtPath<Texture2D>(ikonPath);
        if (ikon != null)
        {
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android, new[] { ikon }, IconKind.Application);
            Debug.Log("[Railway] Ikon aplikasi dipasang.");
        }
        else Debug.LogWarning("[Railway] Ikon tidak ditemukan di " + ikonPath);

        Debug.Log("[Railway] Pengaturan proyek OK: id.zain.railwaysimulator v1.2 IL2CPP ARM64 landscape.");
    }


    // Volume post-processing sinematik (ACES + bloom halus + vignette) untuk kedua scene.
    static void BuatVolumeSinematik()
    {
        var go = new GameObject("VolumeSinematik");
        var volume = go.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 1f;
        var profil = ScriptableObject.CreateInstance<VolumeProfile>();
        string pathProfil = "Assets/Settings/ProfilSinematik.asset";
        var lama = AssetDatabase.LoadAssetAtPath<VolumeProfile>(pathProfil);
        if (lama != null) AssetDatabase.DeleteAsset(pathProfil);
        AssetDatabase.CreateAsset(profil, pathProfil);

        var tonemapping = profil.Add<UnityEngine.Rendering.Universal.Tonemapping>(true);
        tonemapping.mode.Override(UnityEngine.Rendering.Universal.TonemappingMode.ACES);
        var warna = profil.Add<UnityEngine.Rendering.Universal.ColorAdjustments>(true);
        warna.contrast.Override(7f);
        warna.saturation.Override(5f);
        warna.postExposure.Override(0.02f);
        var wb = profil.Add<UnityEngine.Rendering.Universal.WhiteBalance>(true);
        wb.temperature.Override(2f);
        var bloom = profil.Add<UnityEngine.Rendering.Universal.Bloom>(true);
        bloom.threshold.Override(1.05f);
        bloom.intensity.Override(0.18f);
        bloom.scatter.Override(0.55f);
        var vignette = profil.Add<UnityEngine.Rendering.Universal.Vignette>(true);
        vignette.intensity.Override(0.14f);
        vignette.smoothness.Override(0.45f);
        var grain = profil.Add<UnityEngine.Rendering.Universal.FilmGrain>(true);
        grain.intensity.Override(0.05f);
        grain.response.Override(0.6f);
        volume.sharedProfile = profil;
        EditorUtility.SetDirty(profil);
    }

    static void AktifkanPostProcessing(GameObject camGo)
    {
        var data = camGo.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
        if (data == null) data = camGo.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
        data.renderPostProcessing = true;
        data.antialiasing = UnityEngine.Rendering.Universal.AntialiasingMode.SubpixelMorphologicalAntiAliasing;
    }

    // ================= SCENE GAMEPLAY =================
    static void BuatSceneGameplay()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var dunia = RailwayWorld.BangunDunia(denganPemain: true);
        BuatVolumeSinematik();
        var waktuGo = new GameObject("WaktuHariManager");
        waktuGo.AddComponent<WaktuHariManager>();

        // kamera utama
        var camGo = new GameObject("MainCamera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.fieldOfView = 62f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 600f;
        cam.clearFlags = CameraClearFlags.Skybox;
        camGo.AddComponent<AudioListener>();
        AktifkanPostProcessing(camGo);
        var kontrolKamera = camGo.AddComponent<CameraController>();
        kontrolKamera.target = dunia.Pemain.transform;
        kontrolKamera.pemain = dunia.KontrolPemain;
        camGo.transform.position = dunia.Pemain.transform.position + new Vector3(-3f, 2.2f, 3f);

        // HUD
        var canvas = BuatCanvas();
        var joystick = BuatJoystick(canvas.transform);
        dunia.KontrolPemain.joystick = joystick;
        dunia.KontrolPemain.kameraRig = camGo.transform;

        // banner status atas
        var banner = BuatPanel(canvas.transform, "BannerStatus",
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -62f), new Vector2(0f, 0f),
            new Color(0.04f, 0.08f, 0.16f, 0.78f));
        var teksStatus = BuatTeks(banner.transform, "TeksStatus", "Selamat bertugas, Penjaga!",
            Vector2.zero, new Vector2(1100f, 56f), 25, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        BuatTeks(canvas.transform, "TeksJudulKecil", "Indonesia Railway Simulator — Tahap 1.2 Photoreal",
            new Vector2(-520f, 318f), new Vector2(480f, 30f), 17, new Color(1f, 1f, 1f, 0.75f), TextAnchor.MiddleLeft, FontStyle.Bold);
        var teksInfo = BuatTeks(canvas.transform, "TeksInfo", "Status: Aman — tidak ada kereta",
            new Vector2(-520f, 288f), new Vector2(480f, 30f), 17, new Color(0.75f, 0.95f, 0.8f), TextAnchor.MiddleLeft, FontStyle.Normal);

        // tombol aksi kanan
        var (btnPalang, imgPalang) = BuatTombol(canvas.transform, "TombolPalang", "PALANG",
            new Vector2(545f, -255f), new Vector2(185f, 92f), new Color(0.10f, 0.16f, 0.26f, 0.88f), 30);
        var (btnSirene, imgSirene) = BuatTombol(canvas.transform, "TombolSirene", "SIRINE",
            new Vector2(545f, -145f), new Vector2(185f, 84f), new Color(0.10f, 0.16f, 0.26f, 0.88f), 26);
        var (btnLampu, imgLampu) = BuatTombol(canvas.transform, "TombolLampu", "LAMPU",
            new Vector2(545f, -45f), new Vector2(185f, 84f), new Color(0.10f, 0.16f, 0.26f, 0.88f), 26);
        var (btnKamera, _) = BuatTombol(canvas.transform, "TombolKamera", "KAMERA",
            new Vector2(545f, 55f), new Vector2(185f, 84f), new Color(0.12f, 0.30f, 0.45f, 0.88f), 26);
        var (btnMenu, _) = BuatTombol(canvas.transform, "TombolMenu", "MENU",
            new Vector2(565f, 288f), new Vector2(140f, 52f), new Color(0.10f, 0.16f, 0.26f, 0.8f), 20);
        var (btnJeda, _) = BuatTombol(canvas.transform, "TombolJeda", "❚❚ JEDA",
            new Vector2(565f, 228f), new Vector2(140f, 48f), new Color(0.10f, 0.16f, 0.26f, 0.8f), 20);

        // kompas sederhana di bawah banner
        var panelKompas = BuatPanel(canvas.transform, "PanelKompas",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-210f, -108f), new Vector2(210f, -66f),
            new Color(0.04f, 0.08f, 0.16f, 0.72f));
        var stripKompas = BuatTeks(panelKompas.transform, "StripKompas",
            "U · · · TL · · · T · · · TG · · · S · · · BD · · · B · · · BL · · · U · · · TL · · · T · · · TG · · · S · · · BD · · · B · · · BL · · · U",
            Vector2.zero, new Vector2(2880f, 34f), 20, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        var teksArah = BuatTeks(canvas.transform, "TeksArahKompas", "U  0°",
            new Vector2(0f, 262f), new Vector2(200f, 28f), 19, new Color(1f, 0.92f, 0.65f), TextAnchor.MiddleCenter, FontStyle.Bold);
        BuatTeks(canvas.transform, "PenandaKompas", "▼",
            new Vector2(0f, 300f), new Vector2(40f, 24f), 16, new Color(1f, 0.4f, 0.35f), TextAnchor.MiddleCenter, FontStyle.Bold);
        var kompas = canvas.AddComponent<CompassHUD>();
        kompas.kamera = camGo.transform;
        kompas.strip = stripKompas.rectTransform;
        kompas.teksArah = teksArah;

        // panel jeda
        var panelJeda = BuatPanel(canvas.transform, "PanelJeda",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-240f, -170f), new Vector2(240f, 170f),
            new Color(0.05f, 0.09f, 0.18f, 0.96f));
        BuatTeks(panelJeda.transform, "JudulJeda", "JEDA",
            new Vector2(0f, 110f), new Vector2(400f, 48f), 36, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        BuatTeks(panelJeda.transform, "IsiJeda", "Permainan dihentikan sementara.\nTugas jaga perlintasan menunggu Anda.",
            new Vector2(0f, 45f), new Vector2(440f, 60f), 19, new Color(0.92f, 0.95f, 1f), TextAnchor.MiddleCenter, FontStyle.Normal);
        var (btnLanjut, _) = BuatTombol(panelJeda.transform, "TombolLanjut", "▶  LANJUTKAN",
            new Vector2(0f, -35f), new Vector2(340f, 66f), new Color(0.14f, 0.55f, 0.28f, 0.95f), 26);
        var (btnMenuJeda, _) = BuatTombol(panelJeda.transform, "TombolMenuJeda", "MENU UTAMA",
            new Vector2(0f, -118f), new Vector2(340f, 60f), new Color(0.12f, 0.24f, 0.42f, 0.95f), 24);
        panelJeda.SetActive(false);

        BuatTeks(canvas.transform, "TeksPetunjuk",
            "Joystick kiri: berjalan  •  Seret kanan layar: melihat sekeliling  •  Kereta pertama lewat ±6 detik",
            new Vector2(0f, -332f), new Vector2(900f, 30f), 16, new Color(1f, 1f, 1f, 0.7f), TextAnchor.MiddleCenter, FontStyle.Normal);

        // GameManager
        var gmGo = new GameObject("GameManager");
        var gm = gmGo.AddComponent<GameManager>();
        gm.perlintasan = dunia.Perlintasan;
        gm.kereta = dunia.Kereta;
        gm.kamera = kontrolKamera;
        gm.teksStatus = teksStatus;
        gm.teksInfo = teksInfo;
        gm.tombolPalang = btnPalang;
        gm.tombolSirene = btnSirene;
        gm.tombolLampu = btnLampu;
        gm.tombolKamera = btnKamera;
        gm.latarPalang = imgPalang;
        gm.latarSirene = imgSirene;
        gm.latarLampu = imgLampu;
        gm.sumberKlik = gmGo.AddComponent<AudioSource>();
        gm.tombolJeda = btnJeda;
        gm.tombolLanjut = btnLanjut;
        gm.tombolMenuJeda = btnMenuJeda;
        gm.panelJeda = panelJeda;
        // Listener PERSISTEN agar tersimpan di scene (perbaikan 1.2.1 — AddListener runtime tidak terserialisasi).
        UnityEditor.Events.UnityEventTools.AddPersistentListener(btnMenu.onClick, gm.KembaliKeMenu);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Gameplay.unity");
        Debug.Log("[Railway] Scene Gameplay tersimpan.");
    }

    // ================= SCENE MENU =================
    static void BuatSceneMenu()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var dunia = RailwayWorld.BangunDunia(denganPemain: false);
        BuatVolumeSinematik();
        var waktuMenuGo = new GameObject("WaktuHariManager");
        var waktuMenu = waktuMenuGo.AddComponent<WaktuHariManager>();
        waktuMenu.modeMenu = true;

        var camGo = new GameObject("MainCamera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.fieldOfView = 58f;
        cam.farClipPlane = 600f;
        cam.clearFlags = CameraClearFlags.Skybox;
        camGo.AddComponent<AudioListener>();
        AktifkanPostProcessing(camGo);
        camGo.AddComponent<MenuOrbitCamera>();

        // GameManager tanpa UI: menggerakkan palang otomatis saat kereta lewat di latar menu
        var gmGo = new GameObject("GameManagerMenu");
        var gm = gmGo.AddComponent<GameManager>();
        gm.perlintasan = dunia.Perlintasan;
        gm.kereta = dunia.Kereta;
        gm.sumberKlik = gmGo.AddComponent<AudioSource>();

        var canvas = BuatCanvas();
        var ct = canvas.transform;

        // judul
        BuatTeks(ct, "JudulBayangan", "INDONESIA RAILWAY\nSIMULATOR",
            new Vector2(3f, 213f), new Vector2(1100f, 170f), 74, new Color(0f, 0f, 0f, 0.45f), TextAnchor.MiddleCenter, FontStyle.Bold);
        BuatTeks(ct, "Judul", "INDONESIA RAILWAY\nSIMULATOR",
            new Vector2(0f, 216f), new Vector2(1100f, 170f), 74, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        BuatTeks(ct, "SubJudul", "Rasakan sensasi menjadi penjaga perlintasan kereta api di Indonesia!",
            new Vector2(0f, 122f), new Vector2(900f, 36f), 24, new Color(1f, 0.92f, 0.65f), TextAnchor.MiddleCenter, FontStyle.Bold);
        BuatTeks(ct, "Kredit", "Created by AHMAD ZAIN",
            new Vector2(0f, 92f), new Vector2(600f, 30f), 20, new Color(1f, 1f, 1f, 0.85f), TextAnchor.MiddleCenter, FontStyle.Normal);

        var (btnMulai, _) = BuatTombol(ct, "TombolMulai", "▶  MULAI GAME",
            new Vector2(0f, 22f), new Vector2(540f, 108f), new Color(0.14f, 0.55f, 0.28f, 0.97f), 40);
        var (btnGrafis, _) = BuatTombol(ct, "TombolGrafis", "PENGATURAN GRAFIS",
            new Vector2(0f, -84f), new Vector2(460f, 72f), new Color(0.12f, 0.24f, 0.42f, 0.92f), 26);
        var (btnTentang, _) = BuatTombol(ct, "TombolTentang", "TENTANG",
            new Vector2(0f, -168f), new Vector2(460f, 72f), new Color(0.12f, 0.24f, 0.42f, 0.92f), 26);
        var (btnKeluar, _) = BuatTombol(ct, "TombolKeluar", "KELUAR",
            new Vector2(0f, -250f), new Vector2(460f, 64f), new Color(0.45f, 0.16f, 0.16f, 0.92f), 24);

        BuatTeks(ct, "KakiMenu", "Versi 1.2.1  •  Langsung bermain — tanpa login, tanpa internet",
            new Vector2(0f, -330f), new Vector2(1000f, 28f), 16, new Color(1f, 1f, 1f, 0.65f), TextAnchor.MiddleCenter, FontStyle.Normal);

        // panel grafis
        var panelGrafis = BuatPanel(ct, "PanelGrafis",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-330f, -300f), new Vector2(330f, 300f),
            new Color(0.05f, 0.09f, 0.18f, 0.96f));
        BuatTeks(panelGrafis.transform, "JudulGrafis", "PENGATURAN GRAFIS",
            new Vector2(0f, 250f), new Vector2(600f, 44f), 30, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        var teksPreset = BuatTeks(panelGrafis.transform, "TeksPresetAktif", "Grafis aktif: Sedang",
            new Vector2(0f, 208f), new Vector2(600f, 34f), 22, new Color(0.75f, 0.95f, 0.8f), TextAnchor.MiddleCenter, FontStyle.Normal);
        var (pRendah, _) = BuatTombol(panelGrafis.transform, "PresetRendah", "RENDAH — paling ringan",
            new Vector2(0f, 146f), new Vector2(520f, 62f), new Color(0.12f, 0.20f, 0.34f, 0.95f), 23);
        var (pSedang, _) = BuatTombol(panelGrafis.transform, "PresetSedang", "SEDANG — disarankan (30 FPS)",
            new Vector2(0f, 74f), new Vector2(520f, 62f), new Color(0.12f, 0.20f, 0.34f, 0.95f), 23);
        var (pTinggi, _) = BuatTombol(panelGrafis.transform, "PresetTinggi", "TINGGI — sangat realistis",
            new Vector2(0f, 2f), new Vector2(520f, 62f), new Color(0.12f, 0.20f, 0.34f, 0.95f), 23);
        var (pUltra, _) = BuatTombol(panelGrafis.transform, "PresetUltra", "ULTRA REALISTIC — HP kuat (bisa panas)",
            new Vector2(0f, -58f), new Vector2(520f, 56f), new Color(0.35f, 0.18f, 0.42f, 0.95f), 21);
        var (btnDinamis, _) = BuatTombol(panelGrafis.transform, "ResolusiDinamis", "RESOLUSI DINAMIS GPU (FSR): AKTIF",
            new Vector2(0f, -122f), new Vector2(520f, 52f), new Color(0.16f, 0.55f, 0.30f, 0.95f), 21);
        BuatTeks(panelGrafis.transform, "LabelWaktu", "WAKTU HARI (berlaku di permainan)",
            new Vector2(0f, -168f), new Vector2(600f, 30f), 19, new Color(1f, 0.92f, 0.65f), TextAnchor.MiddleCenter, FontStyle.Bold);
        var (btnSiang, _) = BuatTombol(panelGrafis.transform, "WaktuSiang", "☀ SIANG",
            new Vector2(-135f, -204f), new Vector2(250f, 52f), new Color(0.14f, 0.38f, 0.55f, 0.95f), 23);
        var (btnSenja, _) = BuatTombol(panelGrafis.transform, "WaktuSenja", "🌇 SENJA",
            new Vector2(135f, -204f), new Vector2(250f, 52f), new Color(0.55f, 0.28f, 0.16f, 0.95f), 23);
        BuatTeks(panelGrafis.transform, "CatatanGrafis", "Ultra: tekstur 4K + bayangan 4096 — untuk HP kuat, bisa berat/panas di vivo Y05.",
            new Vector2(0f, -240f), new Vector2(620f, 30f), 16, new Color(1f, 0.85f, 0.65f, 0.9f), TextAnchor.MiddleCenter, FontStyle.Normal);
        var (btnTutupGrafis, _) = BuatTombol(panelGrafis.transform, "TutupGrafis", "TUTUP",
            new Vector2(0f, -276f), new Vector2(220f, 46f), new Color(0.45f, 0.16f, 0.16f, 0.95f), 22);

        // panel tentang
        var panelTentang = BuatPanel(ct, "PanelTentang",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-330f, -210f), new Vector2(330f, 210f),
            new Color(0.05f, 0.09f, 0.18f, 0.96f));
        BuatTeks(panelTentang.transform, "JudulTentang", "TENTANG GAME INI",
            new Vector2(0f, 160f), new Vector2(600f, 44f), 30, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        BuatTeks(panelTentang.transform, "IsiTentang",
            "Indonesia Railway Simulator adalah game simulator\npenjaga perlintasan kereta api Indonesia.\n\nTahap 1 (Fondasi): jalan-jalan sebagai penjaga,\nnaik-turunkan palang, nyalakan sirene & lampu,\ndan sambut kereta CC201 yang melintas.\n\nSistem kereta penuh hadir di Tahap 2.",
            new Vector2(0f, 30f), new Vector2(600f, 240f), 21, new Color(0.92f, 0.95f, 1f), TextAnchor.MiddleCenter, FontStyle.Normal);
        BuatTeks(panelTentang.transform, "KreditTentang", "Created by AHMAD ZAIN",
            new Vector2(0f, -118f), new Vector2(600f, 36f), 26, new Color(1f, 0.92f, 0.65f), TextAnchor.MiddleCenter, FontStyle.Bold);
        var (btnTutupTentang, _) = BuatTombol(panelTentang.transform, "TutupTentang", "TUTUP",
            new Vector2(0f, -182f), new Vector2(220f, 50f), new Color(0.45f, 0.16f, 0.16f, 0.95f), 22);

        var menuGo = new GameObject("MainMenuController");
        var menu = menuGo.AddComponent<MainMenuController>();
        menu.panelGrafis = panelGrafis;
        menu.panelTentang = panelTentang;
        menu.tombolPreset = new[] { pRendah, pSedang, pTinggi, pUltra };
        menu.teksPresetAktif = teksPreset;
        menu.tombolResolusiDinamis = btnDinamis;
        menu.teksResolusiDinamis = btnDinamis.GetComponentInChildren<Text>();
        menu.sumberKlik = menuGo.AddComponent<AudioSource>();

        // Listener PERSISTEN agar tersimpan di scene (perbaikan 1.2.1 — AddListener runtime tidak terserialisasi,
        // itulah sebab semua tombol menu mati di build 1.2). Runtime wiring di MainMenuController menjadi cadangan.
        UnityEditor.Events.UnityEventTools.AddPersistentListener(btnMulai.onClick, menu.Mulai);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(btnGrafis.onClick, menu.BukaGrafis);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(btnTentang.onClick, menu.BukaTentang);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(btnKeluar.onClick, menu.Keluar);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(btnTutupGrafis.onClick, menu.TutupPanel);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(btnTutupTentang.onClick, menu.TutupPanel);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(btnDinamis.onClick, menu.GantiResolusiDinamis);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(btnSiang.onClick, menu.PilihSiang);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(btnSenja.onClick, menu.PilihSenja);
        UnityEditor.Events.UnityEventTools.AddIntPersistentListener(pRendah.onClick, menu.PilihPreset, 0);
        UnityEditor.Events.UnityEventTools.AddIntPersistentListener(pSedang.onClick, menu.PilihPreset, 1);
        UnityEditor.Events.UnityEventTools.AddIntPersistentListener(pTinggi.onClick, menu.PilihPreset, 2);
        UnityEditor.Events.UnityEventTools.AddIntPersistentListener(pUltra.onClick, menu.PilihPreset, 3);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
        Debug.Log("[Railway] Scene MainMenu tersimpan.");
    }

    // ================= Pembantu UI =================
    static GameObject BuatCanvas()
    {
        var go = new GameObject("Canvas");
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();

        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();
        return go;
    }

    static GameObject BuatPanel(Transform induk, string nama, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax, Color warna)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
        var img = go.AddComponent<Image>();
        img.color = warna;
        return go;
    }

    static Text BuatTeks(Transform induk, string nama, string isi, Vector2 posisi, Vector2 ukuran,
        int ukuranFont, Color warna, TextAnchor jangkar, FontStyle gaya)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posisi;
        rt.sizeDelta = ukuran;
        var teks = go.AddComponent<Text>();
        teks.text = isi;
        teks.font = FontBawaan;
        teks.fontSize = ukuranFont;
        teks.color = warna;
        teks.alignment = jangkar;
        teks.fontStyle = gaya;
        teks.raycastTarget = false;
        return teks;
    }

    static (Button, Image) BuatTombol(Transform induk, string nama, string label, Vector2 posisi,
        Vector2 ukuran, Color warna, int ukuranFont)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posisi;
        rt.sizeDelta = ukuran;
        var img = go.AddComponent<Image>();
        img.color = warna;
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        var colors = btn.colors;
        colors.pressedColor = new Color(1f, 1f, 1f, 0.75f);
        colors.highlightedColor = new Color(1f, 1f, 1f, 1.1f);
        btn.colors = colors;
        BuatTeks(go.transform, "Label", label, Vector2.zero, ukuran, ukuranFont, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        return (btn, img);
    }

    static VirtualJoystick BuatJoystick(Transform induk)
    {
        // sprite lingkaran untuk joystick
        var tex = new Texture2D(256, 256, TextureFormat.RGBA32, false);
        var px = new Color[256 * 256];
        for (int y = 0; y < 256; y++)
        for (int x = 0; x < 256; x++)
        {
            float d = Vector2.Distance(new Vector2(x, y), new Vector2(128f, 128f));
            px[y * 256 + x] = d < 120f ? Color.white : Color.clear;
        }
        tex.SetPixels(px);
        tex.Apply();
        string path = "Assets/Textures/LingkaranJoystick.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        imp.textureType = TextureImporterType.Sprite;
        imp.SaveAndReimport();
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);

        var latar = new GameObject("JoystickLatar");
        latar.transform.SetParent(induk, false);
        var rtLatar = latar.AddComponent<RectTransform>();
        rtLatar.anchorMin = new Vector2(0f, 0f);
        rtLatar.anchorMax = new Vector2(0f, 0f);
        rtLatar.anchoredPosition = new Vector2(150f, 150f);
        rtLatar.sizeDelta = new Vector2(210f, 210f);
        var imgLatar = latar.AddComponent<Image>();
        imgLatar.sprite = sprite;
        imgLatar.color = new Color(1f, 1f, 1f, 0.16f);

        var gagang = new GameObject("JoystickGagang");
        gagang.transform.SetParent(latar.transform, false);
        var rtGagang = gagang.AddComponent<RectTransform>();
        rtGagang.anchorMin = new Vector2(0.5f, 0.5f);
        rtGagang.anchorMax = new Vector2(0.5f, 0.5f);
        rtGagang.anchoredPosition = Vector2.zero;
        rtGagang.sizeDelta = new Vector2(92f, 92f);
        var imgGagang = gagang.AddComponent<Image>();
        imgGagang.sprite = sprite;
        imgGagang.color = new Color(1f, 1f, 1f, 0.45f);
        imgGagang.raycastTarget = false;

        var joy = latar.AddComponent<VirtualJoystick>();
        joy.latar = rtLatar;
        joy.gagang = rtGagang;
        joy.radius = 80f;
        return joy;
    }
}
