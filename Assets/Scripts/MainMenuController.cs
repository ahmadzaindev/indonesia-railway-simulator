// MainMenuController.cs — Menu utama: Mulai, Pengaturan Grafis, Tentang (Created by AHMAD ZAIN).
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    public GameObject panelGrafis;
    public GameObject panelTentang;
    public Button[] tombolPreset;      // 0 Rendah, 1 Sedang, 2 Tinggi
    public Text teksPresetAktif;
    public Button tombolResolusiDinamis;
    public Text teksResolusiDinamis;
    public AudioSource sumberKlik;

    void Start()
    {
        GraphicsSettingsManager.Terapkan(GraphicsSettingsManager.PresetTersimpan);
        if (sumberKlik != null) sumberKlik.clip = AudioSynth.Klik();
        if (panelGrafis) panelGrafis.SetActive(false);
        if (panelTentang) panelTentang.SetActive(false);
        SegarkanPreset();
    }

    public void Mulai()
    {
        Klik();
        SceneManager.LoadScene("Gameplay");
    }

    public void BukaGrafis() { Klik(); if (panelGrafis) panelGrafis.SetActive(true); if (panelTentang) panelTentang.SetActive(false); }
    public void BukaTentang() { Klik(); if (panelTentang) panelTentang.SetActive(true); if (panelGrafis) panelGrafis.SetActive(false); }
    public void TutupPanel() { Klik(); if (panelGrafis) panelGrafis.SetActive(false); if (panelTentang) panelTentang.SetActive(false); }

    public void PilihPreset(int preset)
    {
        Klik();
        GraphicsSettingsManager.Terapkan(preset);
        SegarkanPreset();
    }

    public void GantiResolusiDinamis()
    {
        Klik();
        GraphicsSettingsManager.AturResolusiDinamis(!GraphicsSettingsManager.ResolusiDinamisAktif);
        SegarkanPreset();
    }

    public void PilihWaktu(bool senja)
    {
        Klik();
        WaktuHariManager.Pilih(senja);
    }

    public void Keluar() { Klik(); Application.Quit(); }

    void Klik() { if (sumberKlik != null) sumberKlik.Play(); }

    void SegarkanPreset()
    {
        int aktif = GraphicsSettingsManager.PresetTersimpan;
        if (teksPresetAktif != null)
            teksPresetAktif.text = "Grafis aktif: " + GraphicsSettingsManager.NamaPreset[aktif];
        if (teksResolusiDinamis != null)
            teksResolusiDinamis.text = "RESOLUSI DINAMIS GPU (FSR): " + (GraphicsSettingsManager.ResolusiDinamisAktif ? "AKTIF" : "MATI");
        if (tombolResolusiDinamis != null)
        {
            var imgD = tombolResolusiDinamis.GetComponent<Image>();
            if (imgD != null)
                imgD.color = GraphicsSettingsManager.ResolusiDinamisAktif ? new Color(0.16f, 0.55f, 0.30f, 0.95f) : new Color(0.12f, 0.20f, 0.34f, 0.9f);
        }
        if (tombolPreset == null) return;
        for (int i = 0; i < tombolPreset.Length; i++)
        {
            if (tombolPreset[i] == null) continue;
            var img = tombolPreset[i].GetComponent<Image>();
            if (img != null)
                img.color = i == aktif ? new Color(0.16f, 0.55f, 0.30f, 0.95f) : new Color(0.12f, 0.20f, 0.34f, 0.9f);
        }
    }
}
