// MainMenuController.cs — Menu utama: Mulai, Pengaturan Grafis, Tentang (Created by AHMAD ZAIN).
// Perbaikan 1.2.1: semua tombol dihubungkan di runtime (listener editor lama tidak tersimpan di scene,
// sehingga tombol mati di build). Wiring runtime hanya dipasang bila belum ada listener persisten.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    public GameObject panelGrafis;
    public GameObject panelTentang;
    public Button[] tombolPreset;      // 0 Rendah, 1 Sedang, 2 Tinggi, 3 Ultra
    public Text teksPresetAktif;
    public Button tombolResolusiDinamis;
    public Text teksResolusiDinamis;
    public AudioSource sumberKlik;

    void Awake()
    {
        PastikanEventSystem();
        HubungkanTombol();
        AmankanRaycast();
    }

    void Start()
    {
        GraphicsSettingsManager.Terapkan(GraphicsSettingsManager.PresetTersimpan);
        if (sumberKlik != null) sumberKlik.clip = AudioSynth.Klik();
        if (panelGrafis) panelGrafis.SetActive(false);
        if (panelTentang) panelTentang.SetActive(false);
        var kaki = CariTeks("KakiMenu");
        if (kaki != null) kaki.text = "Versi 1.2.1  •  Langsung bermain — tanpa login, tanpa internet";
        SegarkanPreset();
    }

    // ---------- Wiring tombol (perbaikan 1.2.1) ----------
    void PastikanEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;
        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>(); // activeInputHandler proyek = Old Input Manager
        Debug.Log("[Menu] EventSystem dibuat ulang karena tidak ditemukan.");
    }

    Button CariTombol(string nama)
    {
        var canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return null;
        foreach (var b in canvas.GetComponentsInChildren<Button>(true))
            if (b.gameObject.name == nama) return b;
        return null;
    }

    Text CariTeks(string nama)
    {
        var canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return null;
        foreach (var t in canvas.GetComponentsInChildren<Text>(true))
            if (t.gameObject.name == nama) return t;
        return null;
    }

    static void Pasang(Button b, UnityEngine.Events.UnityAction aksi)
    {
        if (b == null) return;
        b.interactable = true;
        if (b.targetGraphic != null) b.targetGraphic.raycastTarget = true;
        // Bila scene hasil regenerasi sudah punya listener persisten, jangan dobel.
        if (b.onClick.GetPersistentEventCount() == 0)
            b.onClick.AddListener(aksi);
    }

    void HubungkanTombol()
    {
        Pasang(CariTombol("TombolMulai"), Mulai);
        Pasang(CariTombol("TombolGrafis"), BukaGrafis);
        Pasang(CariTombol("TombolTentang"), BukaTentang);
        Pasang(CariTombol("TombolKeluar"), Keluar);
        Pasang(CariTombol("TutupGrafis"), TutupPanel);
        Pasang(CariTombol("TutupTentang"), TutupPanel);
        Pasang(CariTombol("ResolusiDinamis"), GantiResolusiDinamis);
        Pasang(CariTombol("WaktuSiang"), PilihSiang);
        Pasang(CariTombol("WaktuSenja"), PilihSenja);
        Pasang(CariTombol("PresetRendah"), () => PilihPreset(0));
        Pasang(CariTombol("PresetSedang"), () => PilihPreset(1));
        Pasang(CariTombol("PresetTinggi"), () => PilihPreset(2));
        Pasang(CariTombol("PresetUltra"), () => PilihPreset(3));
    }

    // Teks/dekorasi tidak boleh menelan sentuhan; panel tetap memblokir klik di belakangnya.
    void AmankanRaycast()
    {
        var canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;
        foreach (var t in canvas.GetComponentsInChildren<Text>(true))
            t.raycastTarget = false;
        foreach (var b in canvas.GetComponentsInChildren<Button>(true))
        {
            b.interactable = true;
            if (b.targetGraphic != null) b.targetGraphic.raycastTarget = true;
        }
    }

    // ---------- Aksi menu ----------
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

    public void PilihSiang() => PilihWaktu(false);
    public void PilihSenja() => PilihWaktu(true);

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
