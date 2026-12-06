// WaktuHariManager.cs — Mode Siang / Senja / Malam (1.2.2 menambah Malam berbintang).
// Mengatur matahari/bulan, skybox, ambient, kabut, awan, dan post-processing tanpa mengubah gameplay.
using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class WaktuHariManager : MonoBehaviour
{
    public const string KunciWaktu = "WaktuHari"; // 0 Siang, 1 Senja, 2 Malam
    public bool modeMenu; // menu utama memakai latar senja
    public static bool SenjaAktif { get; private set; }
    public static int ModeAktif { get; private set; } = 1; // 0 Siang, 1 Senja, 2 Malam
    public static bool MalamAktif => ModeAktif == 2;
    public static string NamaMode(int mode) => mode switch { 0 => "Siang", 2 => "Malam", _ => "Senja" };
    public static bool GelapAktif => ModeAktif != 0; // senja atau malam: lampu menyala
    public static event Action<int> SaatModeBerubah;

    static Material langitMalam;
    static GameObject bintangObjek;

    void Start()
    {
        if (modeMenu) TerapkanMode(1);
        else TerapkanMode(PlayerPrefs.GetInt(KunciWaktu, 1));
    }

    public static void Pilih(bool senja) => PilihMode(senja ? 1 : 0);

    public static void PilihMode(int mode)
    {
        mode = Mathf.Clamp(mode, 0, 2);
        PlayerPrefs.SetInt(KunciWaktu, mode);
        PlayerPrefs.Save();
        TerapkanMode(mode);
    }

    public static void Terapkan(bool senja) => TerapkanMode(senja ? 1 : 0);

    public static void TerapkanMode(int mode)
    {
        ModeAktif = Mathf.Clamp(mode, 0, 2);
        bool senja = ModeAktif == 1;
        bool malam = ModeAktif == 2;
        SenjaAktif = senja;
        SaatModeBerubah?.Invoke(ModeAktif);

        if (malam)
        {
            TerapkanMalam();
            Debug.Log("[Waktu] Mode diterapkan: Malam");
            return;
        }
        AturBintang(false);

        var matahariGo = GameObject.Find("Matahari");
        if (matahariGo != null)
        {
            var cahaya = matahariGo.GetComponent<Light>();
            if (senja)
            {
                matahariGo.transform.rotation = Quaternion.Euler(7f, -118f, 0f);
                cahaya.color = new Color(1f, 0.50f, 0.24f);
                cahaya.intensity = 1.15f;
                cahaya.shadowStrength = 0.95f;
            }
            else
            {
                matahariGo.transform.rotation = Quaternion.Euler(52f, -35f, 0f);
                cahaya.color = new Color(1f, 0.96f, 0.88f);
                cahaya.intensity = 1.7f;
                cahaya.shadowStrength = 0.92f;
            }
        }

        // skybox gradien foto: siang biru, senja ungu-oranye
        var langitGradien = Resources.Load<Material>(senja ? "LangitSenjaTex" : "LangitSiangTex");
        if (langitGradien != null) RenderSettings.skybox = langitGradien;

        var langit = RenderSettings.skybox;
        if (langit != null && langitGradien == null)
        {
            if (senja)
            {
                langit.SetColor("_SkyTint", new Color(0.30f, 0.22f, 0.50f));
                langit.SetColor("_GroundColor", new Color(0.24f, 0.16f, 0.13f));
                langit.SetFloat("_AtmosphereThickness", 2.6f);
                langit.SetFloat("_Exposure", 1.0f);
                langit.SetFloat("_SunSize", 0.07f);
            }
            else
            {
                langit.SetColor("_SkyTint", new Color(0.28f, 0.47f, 0.82f));
                langit.SetColor("_GroundColor", new Color(0.28f, 0.32f, 0.24f));
                langit.SetFloat("_AtmosphereThickness", 0.85f);
                langit.SetFloat("_Exposure", 1.12f);
                langit.SetFloat("_SunSize", 0.045f);
            }
        }

        if (senja)
        {
            RenderSettings.ambientSkyColor = new Color(0.40f, 0.30f, 0.48f);
            RenderSettings.ambientEquatorColor = new Color(0.52f, 0.36f, 0.26f);
            RenderSettings.ambientGroundColor = new Color(0.20f, 0.15f, 0.12f);
            RenderSettings.ambientIntensity = 0.9f;
            RenderSettings.fogColor = new Color(0.82f, 0.50f, 0.38f);
            RenderSettings.reflectionIntensity = 0.6f;
        }
        else
        {
            RenderSettings.ambientSkyColor = new Color(0.48f, 0.58f, 0.78f);
            RenderSettings.ambientEquatorColor = new Color(0.50f, 0.52f, 0.44f);
            RenderSettings.ambientGroundColor = new Color(0.26f, 0.27f, 0.21f);
            RenderSettings.ambientIntensity = 0.95f;
            RenderSettings.fogColor = new Color(0.66f, 0.74f, 0.86f);
            RenderSettings.reflectionIntensity = 0.8f;
        }

        // semua awan foto: kemerahan saat senja, putih natural saat siang
        foreach (var mr in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
        {
            if (mr.sharedMaterial != null && mr.sharedMaterial.name == "AwanFoto")
                mr.sharedMaterial.color = senja
                    ? new Color(1f, 0.66f, 0.52f, 0.92f)
                    : new Color(1f, 1f, 1f, 0.92f);
        }

        var lampuPos = GameObject.Find("LampuInteriorPos");
        if (lampuPos != null)
        {
            var lp = lampuPos.GetComponent<Light>();
            if (lp != null) lp.intensity = senja ? 1.1f : 0.55f;
        }

        var volume = FindFirstObjectByType<Volume>();
        if (volume != null && volume.sharedProfile != null)
        {
            if (volume.sharedProfile.TryGet<WhiteBalance>(out var wb))
                wb.temperature.Override(senja ? 14f : 2f);
            if (volume.sharedProfile.TryGet<ColorAdjustments>(out var warna))
            {
                warna.saturation.Override(senja ? 12f : 5f);
                warna.postExposure.Override(senja ? 0.0f : 0.02f);
            }
            if (volume.sharedProfile.TryGet<Bloom>(out var bloom))
                bloom.intensity.Override(senja ? 0.30f : 0.18f);
        }
        Debug.Log("[Waktu] Mode diterapkan: " + (senja ? "Senja" : "Siang"));
    }

    // ---------- 1.2.2: Malam berbintang ----------
    static void TerapkanMalam()
    {
        // bulan: cahaya biru lembut dari arah berlawanan matahari senja
        var matahariGo = GameObject.Find("Matahari");
        if (matahariGo != null)
        {
            var cahaya = matahariGo.GetComponent<Light>();
            matahariGo.transform.rotation = Quaternion.Euler(38f, 55f, 0f);
            cahaya.color = new Color(0.62f, 0.72f, 1f);
            cahaya.intensity = 0.42f;
            cahaya.shadowStrength = 0.55f;
        }

        // langit malam: material skybox prosedural gelap + bintang partikel titik
        if (langitMalam == null)
        {
            langitMalam = new Material(Shader.Find("Skybox/Procedural"));
            langitMalam.SetColor("_SkyTint", new Color(0.03f, 0.05f, 0.14f));
            langitMalam.SetColor("_GroundColor", new Color(0.02f, 0.02f, 0.04f));
            langitMalam.SetFloat("_AtmosphereThickness", 0.55f);
            langitMalam.SetFloat("_Exposure", 0.55f);
            langitMalam.SetFloat("_SunSize", 0.02f);
        }
        RenderSettings.skybox = langitMalam;
        AturBintang(true);

        RenderSettings.ambientSkyColor = new Color(0.10f, 0.13f, 0.24f);
        RenderSettings.ambientEquatorColor = new Color(0.08f, 0.09f, 0.15f);
        RenderSettings.ambientGroundColor = new Color(0.03f, 0.03f, 0.05f);
        RenderSettings.ambientIntensity = 0.85f;
        RenderSettings.fogColor = new Color(0.05f, 0.07f, 0.14f);
        RenderSettings.reflectionIntensity = 0.45f;

        foreach (var mr in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
        {
            if (mr.sharedMaterial != null && mr.sharedMaterial.name == "AwanFoto")
                mr.sharedMaterial.color = new Color(0.25f, 0.28f, 0.40f, 0.85f);
        }

        var lampuPos = GameObject.Find("LampuInteriorPos");
        if (lampuPos != null)
        {
            var lp = lampuPos.GetComponent<Light>();
            if (lp != null) lp.intensity = 1.5f;
        }

        var volume = FindFirstObjectByType<Volume>();
        if (volume != null && volume.sharedProfile != null)
        {
            if (volume.sharedProfile.TryGet<WhiteBalance>(out var wb))
                wb.temperature.Override(-8f);
            if (volume.sharedProfile.TryGet<ColorAdjustments>(out var warna))
            {
                warna.saturation.Override(4f);
                warna.postExposure.Override(0.10f);
            }
            if (volume.sharedProfile.TryGet<Bloom>(out var bloom))
                bloom.intensity.Override(0.45f);
        }
    }

    static void AturBintang(bool tampil)
    {
        if (bintangObjek == null && tampil)
        {
            bintangObjek = new GameObject("BintangMalam122");
            var ps = bintangObjek.AddComponent<ParticleSystem>();
            var utama = ps.main;
            utama.loop = false;
            utama.playOnAwake = false;
            utama.startLifetime = float.PositiveInfinity;
            utama.startSpeed = 0f;
            utama.startSize = 0.55f;
            utama.startColor = new Color(1f, 1f, 1f, 0.95f);
            utama.maxParticles = 900;
            utama.simulationSpace = ParticleSystemSimulationSpace.World;
            var emisi = ps.emission;
            emisi.enabled = false;
            var bentuk = ps.shape;
            bentuk.enabled = false;
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            renderer.material.color = Color.white;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            var rnd = new System.Random(122);
            var partikel = new ParticleSystem.Particle[900];
            for (int i = 0; i < partikel.Length; i++)
            {
                // titik bintang di kubah langit radius 420, hanya belahan atas
                float az = (float)(rnd.NextDouble() * Math.PI * 2.0);
                float el = 0.18f + (float)rnd.NextDouble() * 1.35f;
                var pos = new Vector3(
                    Mathf.Cos(el) * Mathf.Cos(az) * 420f,
                    Mathf.Sin(el) * 420f,
                    Mathf.Cos(el) * Mathf.Sin(az) * 420f);
                partikel[i].position = pos;
                partikel[i].startSize = 0.35f + (float)rnd.NextDouble() * 0.9f;
                partikel[i].startColor = new Color(1f, 1f, 1f, 0.55f + (float)rnd.NextDouble() * 0.45f);
                partikel[i].remainingLifetime = float.PositiveInfinity;
                partikel[i].startLifetime = float.PositiveInfinity;
            }
            ps.SetParticles(partikel, partikel.Length);
            ps.Play();
        }
        if (bintangObjek != null) bintangObjek.SetActive(tampil);
    }
}
