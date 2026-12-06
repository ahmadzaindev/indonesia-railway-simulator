// WaktuHariManager.cs — Mode Siang / Senja (sunset) Tahap 1.1 Realistic Graphics.
// Mengatur matahari, skybox, ambient, kabut, awan, dan post-processing tanpa mengubah gameplay.
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class WaktuHariManager : MonoBehaviour
{
    public const string KunciWaktu = "WaktuHari"; // 0 Siang, 1 Senja
    public bool modeMenu; // menu utama memakai latar senja
    public static bool SenjaAktif { get; private set; }

    void Start()
    {
        if (modeMenu) Terapkan(true);
        else Terapkan(PlayerPrefs.GetInt(KunciWaktu, 0) == 1);
    }

    public static void Pilih(bool senja)
    {
        PlayerPrefs.SetInt(KunciWaktu, senja ? 1 : 0);
        PlayerPrefs.Save();
        Terapkan(senja);
    }

    public static void Terapkan(bool senja)
    {
        SenjaAktif = senja;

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
}
