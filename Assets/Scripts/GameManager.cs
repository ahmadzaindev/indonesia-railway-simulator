// GameManager.cs — Menghubungkan tombol HUD, urutan otomatis kereta datang, dan teks status.
// Perbaikan 1.2.1: tombol MENU dihubungkan di runtime (listener editor lama tidak tersimpan di scene);
// menu jeda lengkap dibangun di runtime: Lanjut, Pengaturan Grafis, Tentang, Menu Utama, Keluar.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public CrossingController perlintasan;
    public TrainController kereta;
    public CameraController kamera;

    public Text teksStatus;
    public Text teksInfo;
    public Button tombolPalang, tombolSirene, tombolLampu, tombolKamera;
    public Button tombolJeda, tombolLanjut, tombolMenuJeda;
    public GameObject panelJeda;
    public Image latarPalang, latarSirene, latarLampu;
    public AudioSource sumberKlik;

    bool sireneManual;
    bool lampuManual;
    bool mode122; // 1.2.2: jadwal & perlintasan dikendalikan Fitur122

    // Menu jeda runtime (1.2.1)
    GameObject jedaOverlay;
    GameObject jedaPanelUtama;
    GameObject jedaPanelGrafis;
    GameObject jedaPanelTentang;
    Text jedaTeksPreset;
    Text jedaTeksDinamis;
    Button[] jedaTombolPreset;
    Button jedaTombolDinamis;

    static Font FontUI => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    static readonly Color WarnaAktif = new Color(0.85f, 0.22f, 0.18f, 0.92f);
    static readonly Color WarnaNonaktif = new Color(0.10f, 0.16f, 0.26f, 0.82f);

    void Start()
    {
        GraphicsSettingsManager.Terapkan(GraphicsSettingsManager.PresetTersimpan);
        if (sumberKlik != null) sumberKlik.clip = AudioSynth.Klik();

        if (kereta != null)
        {
            kereta.SaatMendekat += KeretaMendekat;
            kereta.SaatLewat += KeretaLewat;
        }

        if (tombolPalang) tombolPalang.onClick.AddListener(TekanPalang);
        if (tombolSirene) tombolSirene.onClick.AddListener(TekanSirene);
        if (tombolLampu) tombolLampu.onClick.AddListener(TekanLampu);
        if (tombolKamera) tombolKamera.onClick.AddListener(TekanKamera);
        if (tombolJeda) tombolJeda.onClick.AddListener(Jeda);
        if (tombolLanjut) tombolLanjut.onClick.AddListener(Lanjut);
        if (tombolMenuJeda) tombolMenuJeda.onClick.AddListener(KembaliKeMenu);
        if (panelJeda) panelJeda.SetActive(false);
        Time.timeScale = 1f;

        // Perbaikan 1.2.1 — hanya di scene Gameplay (tombolJeda terisi):
        if (tombolJeda != null)
        {
            PastikanEventSystem();
            var btnMenu = CariTombol("TombolMenu");
            if (btnMenu != null && btnMenu.onClick.GetPersistentEventCount() == 0)
                btnMenu.onClick.AddListener(KembaliKeMenu);
            var judulKecil = CariTeks("TeksJudulKecil");
            if (judulKecil != null) judulKecil.text = "Indonesia Railway Simulator — Tahap 1.2.2";
            var petunjuk = CariTeks("TeksPetunjuk");
            if (petunjuk != null) petunjuk.text = "Joystick kiri: berjalan  •  Seret kanan layar: melihat sekeliling  •  Tombol JEDA: menu";
            BangunMenuJeda();

            // 1.2.2 — kontrol manual palang+sirene, stasiun 9 jalur, pencet objek:
            var pemain = FindFirstObjectByType<PlayerController>();
            if (pemain != null && perlintasan != null)
            {
                mode122 = true;
                var fitur = gameObject.AddComponent<Fitur122>();
                fitur.Inisialisasi(this, perlintasan, pemain);
            }
        }

        AturStatus("Selamat bertugas, Penjaga! Jalan-jalan dulu keliling perlintasan.");
        SegarkanTombol();
    }

    void OnDestroy()
    {
        if (kereta != null)
        {
            kereta.SaatMendekat -= KeretaMendekat;
            kereta.SaatLewat -= KeretaLewat;
        }
    }

    void Update()
    {
        if (mode122) return;
        if (kereta != null && kereta.SedangMelintas)
            AturStatus("KERETA MELINTAS — tetap di tempat aman!");
        if (teksInfo != null && kereta != null)
            teksInfo.text = kereta.DalamZonaPeringatan
                ? "Status: KERETA DATANG"
                : "Status: Aman — tidak ada kereta";
    }

    void KeretaMendekat()
    {
        if (perlintasan == null) return;
        perlintasan.AturPeringatan(true);
        perlintasan.AturSirene(true);
        perlintasan.TurunkanPalang();
        AturStatus("PERHATIAN! Kereta akan melintas — palang diturunkan.");
        SegarkanTombol();
    }

    void KeretaLewat()
    {
        if (perlintasan == null) return;
        perlintasan.NaikkanPalang();
        perlintasan.AturPeringatan(lampuManual);
        perlintasan.AturSirene(sireneManual);
        AturStatus("Kereta sudah lewat — palang dibuka. Jalan aman kembali.");
        SegarkanTombol();
    }

    void TekanPalang()
    {
        Klik();
        if (kereta != null && kereta.DalamZonaPeringatan)
        {
            AturStatus("Tidak bisa — kereta sedang datang/melintas!");
            return;
        }
        perlintasan.AlihPalang();
        AturStatus(perlintasan.PalangTurun ? "Palang diturunkan." : "Palang dinaikkan.");
        SegarkanTombol();
    }

    void TekanSirene()
    {
        Klik();
        sireneManual = !sireneManual;
        if (kereta == null || !kereta.DalamZonaPeringatan)
            perlintasan.AturSirene(sireneManual);
        SegarkanTombol();
    }

    void TekanLampu()
    {
        Klik();
        lampuManual = !lampuManual;
        if (kereta == null || !kereta.DalamZonaPeringatan)
            perlintasan.AturPeringatan(lampuManual);
        SegarkanTombol();
    }

    void TekanKamera()
    {
        Klik();
        if (kamera != null) kamera.GantiMode();
        AturStatus(kamera != null && kamera.ModePertama
            ? "Kamera: Orang Pertama (First Person)"
            : "Kamera: Orang Ketiga (Third Person)");
    }

    public void Jeda()
    {
        Klik();
        Time.timeScale = 0f;
        if (jedaOverlay != null)
        {
            jedaOverlay.SetActive(true);
            TampilkanJeda(jedaPanelUtama);
        }
        else if (panelJeda) panelJeda.SetActive(true);
    }

    public void Lanjut()
    {
        Klik();
        Time.timeScale = 1f;
        if (jedaOverlay != null) jedaOverlay.SetActive(false);
        if (panelJeda) panelJeda.SetActive(false);
    }

    // ---------- Menu jeda runtime (1.2.1) ----------
    void PastikanEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;
        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();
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

    void TampilkanJeda(GameObject panel)
    {
        if (jedaPanelUtama) jedaPanelUtama.SetActive(panel == jedaPanelUtama);
        if (jedaPanelGrafis) jedaPanelGrafis.SetActive(panel == jedaPanelGrafis);
        if (jedaPanelTentang) jedaPanelTentang.SetActive(panel == jedaPanelTentang);
    }

    static GameObject BuatPanelUI(Transform induk, string nama, Vector2 anchorMin, Vector2 anchorMax,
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

    static Text BuatTeksUI(Transform induk, string nama, string isi, Vector2 posisi, Vector2 ukuran,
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
        teks.font = FontUI;
        teks.fontSize = ukuranFont;
        teks.color = warna;
        teks.alignment = jangkar;
        teks.fontStyle = gaya;
        teks.raycastTarget = false;
        return teks;
    }

    static Button BuatTombolUI(Transform induk, string nama, string label, Vector2 posisi,
        Vector2 ukuran, Color warna, int ukuranFont, UnityEngine.Events.UnityAction aksi)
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
        img.raycastTarget = true;
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.interactable = true;
        var colors = btn.colors;
        colors.pressedColor = new Color(1f, 1f, 1f, 0.75f);
        colors.highlightedColor = new Color(1f, 1f, 1f, 1.1f);
        btn.colors = colors;
        if (aksi != null) btn.onClick.AddListener(aksi);
        BuatTeksUI(go.transform, "Label", label, Vector2.zero, ukuran, ukuranFont, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        return btn;
    }

    void BangunMenuJeda()
    {
        var canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;
        var ct = canvas.transform;

        jedaOverlay = BuatPanelUI(ct, "JedaOverlay121",
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.55f));
        jedaOverlay.transform.SetAsLastSibling();

        // Panel utama jeda
        jedaPanelUtama = BuatPanelUI(jedaOverlay.transform, "JedaUtama121",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-260f, -300f), new Vector2(260f, 300f),
            new Color(0.05f, 0.09f, 0.18f, 0.97f));
        BuatTeksUI(jedaPanelUtama.transform, "JudulJeda121", "JEDA",
            new Vector2(0f, 240f), new Vector2(440f, 52f), 40, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        BuatTeksUI(jedaPanelUtama.transform, "IsiJeda121", "Permainan dihentikan sementara.",
            new Vector2(0f, 196f), new Vector2(460f, 34f), 20, new Color(0.92f, 0.95f, 1f), TextAnchor.MiddleCenter, FontStyle.Normal);
        BuatTombolUI(jedaPanelUtama.transform, "JedaLanjut121", "▶  LANJUTKAN",
            new Vector2(0f, 128f), new Vector2(380f, 72f), new Color(0.14f, 0.55f, 0.28f, 0.97f), 28, Lanjut);
        BuatTombolUI(jedaPanelUtama.transform, "JedaGrafis121", "PENGATURAN GRAFIS",
            new Vector2(0f, 44f), new Vector2(380f, 66f), new Color(0.12f, 0.24f, 0.42f, 0.95f), 25,
            () => { Klik(); TampilkanJeda(jedaPanelGrafis); SegarkanJedaGrafis(); });
        BuatTombolUI(jedaPanelUtama.transform, "JedaTentang121", "TENTANG",
            new Vector2(0f, -36f), new Vector2(380f, 66f), new Color(0.12f, 0.24f, 0.42f, 0.95f), 25,
            () => { Klik(); TampilkanJeda(jedaPanelTentang); });
        BuatTombolUI(jedaPanelUtama.transform, "JedaMenu121", "MENU UTAMA",
            new Vector2(0f, -116f), new Vector2(380f, 66f), new Color(0.12f, 0.24f, 0.42f, 0.95f), 25, KembaliKeMenu);
        BuatTombolUI(jedaPanelUtama.transform, "JedaKeluar121", "KELUAR",
            new Vector2(0f, -196f), new Vector2(380f, 62f), new Color(0.45f, 0.16f, 0.16f, 0.95f), 24,
            () => { Klik(); Application.Quit(); });
        BuatTeksUI(jedaPanelUtama.transform, "KakiJeda121", "Indonesia Railway Simulator — Tahap 1.2.2",
            new Vector2(0f, -262f), new Vector2(460f, 28f), 16, new Color(1f, 1f, 1f, 0.65f), TextAnchor.MiddleCenter, FontStyle.Normal);

        // Panel grafis
        jedaPanelGrafis = BuatPanelUI(jedaOverlay.transform, "JedaGrafisPanel121",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-330f, -310f), new Vector2(330f, 310f),
            new Color(0.05f, 0.09f, 0.18f, 0.97f));
        BuatTeksUI(jedaPanelGrafis.transform, "JudulGrafis121", "PENGATURAN GRAFIS",
            new Vector2(0f, 258f), new Vector2(600f, 44f), 30, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        jedaTeksPreset = BuatTeksUI(jedaPanelGrafis.transform, "TeksPreset121", "Grafis aktif: Sedang",
            new Vector2(0f, 216f), new Vector2(600f, 34f), 22, new Color(0.75f, 0.95f, 0.8f), TextAnchor.MiddleCenter, FontStyle.Normal);
        jedaTombolPreset = new Button[4];
        jedaTombolPreset[0] = BuatTombolUI(jedaPanelGrafis.transform, "JedaPresetRendah121", "RENDAH — paling ringan",
            new Vector2(0f, 154f), new Vector2(520f, 62f), new Color(0.12f, 0.20f, 0.34f, 0.95f), 23, () => PilihPresetJeda(0));
        jedaTombolPreset[1] = BuatTombolUI(jedaPanelGrafis.transform, "JedaPresetSedang121", "SEDANG — disarankan (30 FPS)",
            new Vector2(0f, 82f), new Vector2(520f, 62f), new Color(0.12f, 0.20f, 0.34f, 0.95f), 23, () => PilihPresetJeda(1));
        jedaTombolPreset[2] = BuatTombolUI(jedaPanelGrafis.transform, "JedaPresetTinggi121", "TINGGI — sangat realistis",
            new Vector2(0f, 10f), new Vector2(520f, 62f), new Color(0.12f, 0.20f, 0.34f, 0.95f), 23, () => PilihPresetJeda(2));
        jedaTombolPreset[3] = BuatTombolUI(jedaPanelGrafis.transform, "JedaPresetUltra121", "ULTRA REALISTIC — HP kuat (bisa panas)",
            new Vector2(0f, -52f), new Vector2(520f, 56f), new Color(0.35f, 0.18f, 0.42f, 0.95f), 21, () => PilihPresetJeda(3));
        jedaTombolDinamis = BuatTombolUI(jedaPanelGrafis.transform, "JedaDinamis121", "RESOLUSI DINAMIS GPU (FSR): AKTIF",
            new Vector2(0f, -116f), new Vector2(520f, 52f), new Color(0.16f, 0.55f, 0.30f, 0.95f), 21, GantiDinamisJeda);
        jedaTeksDinamis = jedaTombolDinamis.GetComponentInChildren<Text>();
        BuatTeksUI(jedaPanelGrafis.transform, "LabelWaktu121", "WAKTU HARI (berlaku di permainan)",
            new Vector2(0f, -162f), new Vector2(600f, 30f), 19, new Color(1f, 0.92f, 0.65f), TextAnchor.MiddleCenter, FontStyle.Bold);
        BuatTombolUI(jedaPanelGrafis.transform, "JedaSiang121", "☀ SIANG",
            new Vector2(-178f, -198f), new Vector2(164f, 52f), new Color(0.14f, 0.38f, 0.55f, 0.95f), 22,
            () => { Klik(); WaktuHariManager.PilihMode(0); });
        BuatTombolUI(jedaPanelGrafis.transform, "JedaSenja121", "🌇 SENJA",
            new Vector2(0f, -198f), new Vector2(164f, 52f), new Color(0.55f, 0.28f, 0.16f, 0.95f), 22,
            () => { Klik(); WaktuHariManager.PilihMode(1); });
        BuatTombolUI(jedaPanelGrafis.transform, "JedaMalam122", "🌙 MALAM",
            new Vector2(178f, -198f), new Vector2(164f, 52f), new Color(0.10f, 0.12f, 0.32f, 0.95f), 22,
            () => { Klik(); WaktuHariManager.PilihMode(2); });
        BuatTeksUI(jedaPanelGrafis.transform, "CatatanGrafis121", "Ultra: tekstur 4K + bayangan 4096 — untuk HP kuat, bisa berat/panas di vivo Y05.",
            new Vector2(0f, -236f), new Vector2(620f, 30f), 16, new Color(1f, 0.85f, 0.65f, 0.9f), TextAnchor.MiddleCenter, FontStyle.Normal);
        BuatTombolUI(jedaPanelGrafis.transform, "JedaTutupGrafis121", "TUTUP",
            new Vector2(0f, -276f), new Vector2(220f, 46f), new Color(0.45f, 0.16f, 0.16f, 0.95f), 22,
            () => { Klik(); TampilkanJeda(jedaPanelUtama); });

        // Panel tentang
        jedaPanelTentang = BuatPanelUI(jedaOverlay.transform, "JedaTentangPanel121",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-330f, -220f), new Vector2(330f, 220f),
            new Color(0.05f, 0.09f, 0.18f, 0.97f));
        BuatTeksUI(jedaPanelTentang.transform, "JudulTentang121", "TENTANG GAME INI",
            new Vector2(0f, 168f), new Vector2(600f, 44f), 30, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        BuatTeksUI(jedaPanelTentang.transform, "IsiTentang121",
            "Indonesia Railway Simulator adalah game simulator\npenjaga perlintasan kereta api Indonesia.\n\nTahap 1.2.2: palang & sirene manual (pencet objek),\nStasiun Zain 9 jalur, kereta CC201/KRL/Babaranjang,\nkendaraan, NPC, mode malam & hujan, mati lampu.\n\nSistem kereta penuh hadir di Tahap 2.",
            new Vector2(0f, 38f), new Vector2(600f, 240f), 21, new Color(0.92f, 0.95f, 1f), TextAnchor.MiddleCenter, FontStyle.Normal);
        BuatTeksUI(jedaPanelTentang.transform, "KreditTentang121", "Created by AHMAD ZAIN",
            new Vector2(0f, -110f), new Vector2(600f, 36f), 26, new Color(1f, 0.92f, 0.65f), TextAnchor.MiddleCenter, FontStyle.Bold);
        BuatTombolUI(jedaPanelTentang.transform, "JedaTutupTentang121", "TUTUP",
            new Vector2(0f, -178f), new Vector2(220f, 50f), new Color(0.45f, 0.16f, 0.16f, 0.95f), 22,
            () => { Klik(); TampilkanJeda(jedaPanelUtama); });

        TampilkanJeda(jedaPanelUtama);
        jedaOverlay.SetActive(false);
        SegarkanJedaGrafis();
    }

    void PilihPresetJeda(int preset)
    {
        Klik();
        GraphicsSettingsManager.Terapkan(preset);
        SegarkanJedaGrafis();
    }

    void GantiDinamisJeda()
    {
        Klik();
        GraphicsSettingsManager.AturResolusiDinamis(!GraphicsSettingsManager.ResolusiDinamisAktif);
        SegarkanJedaGrafis();
    }

    void SegarkanJedaGrafis()
    {
        int aktif = GraphicsSettingsManager.PresetTersimpan;
        if (jedaTeksPreset != null)
            jedaTeksPreset.text = "Grafis aktif: " + GraphicsSettingsManager.NamaPreset[aktif];
        if (jedaTeksDinamis != null)
            jedaTeksDinamis.text = "RESOLUSI DINAMIS GPU (FSR): " + (GraphicsSettingsManager.ResolusiDinamisAktif ? "AKTIF" : "MATI");
        if (jedaTombolDinamis != null)
        {
            var imgD = jedaTombolDinamis.GetComponent<Image>();
            if (imgD != null)
                imgD.color = GraphicsSettingsManager.ResolusiDinamisAktif ? new Color(0.16f, 0.55f, 0.30f, 0.95f) : new Color(0.12f, 0.20f, 0.34f, 0.9f);
        }
        if (jedaTombolPreset == null) return;
        for (int i = 0; i < jedaTombolPreset.Length; i++)
        {
            if (jedaTombolPreset[i] == null) continue;
            var img = jedaTombolPreset[i].GetComponent<Image>();
            if (img != null)
                img.color = i == aktif ? new Color(0.16f, 0.55f, 0.30f, 0.95f) : new Color(0.12f, 0.20f, 0.34f, 0.9f);
        }
    }

    public void KembaliKeMenu()
    {
        Klik();
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void Klik() { if (sumberKlik != null) sumberKlik.Play(); }

    void AturStatus(string teks) { if (teksStatus != null) teksStatus.text = teks; }

    void SegarkanTombol()
    {
        if (perlintasan == null) return;
        if (latarPalang) latarPalang.color = perlintasan.PalangTurun ? WarnaAktif : WarnaNonaktif;
        if (latarSirene) latarSirene.color = perlintasan.SireneAktif ? WarnaAktif : WarnaNonaktif;
        if (latarLampu) latarLampu.color = perlintasan.PeringatanAktif ? WarnaAktif : WarnaNonaktif;
    }
}
