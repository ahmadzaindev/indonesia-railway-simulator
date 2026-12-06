// Fitur122.cs — Pengendali fitur 1.2.2: interaksi pencet objek (tanpa tombol teks layar),
// palang & sirene manual, dua mode gerak, duduk, bersih-bersih, tanda KERETA DATANG,
// mode malam & hujan, mati lampu + genset, bendera merah darurat, notifikasi & laporan.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Fitur122 : MonoBehaviour
{
    public JadwalKereta122 Jadwal { get; private set; }
    public Kendaraan122 Kendaraan { get; private set; }
    public RefDunia122 Dunia { get; private set; }
    public Npc122 Npc { get; private set; }

    public bool PalangOtomatis { get; private set; }
    public bool SireneModeSaklar { get; private set; }   // false = Tahan
    public bool SireneManualAktif { get; private set; }
    public bool MatiLampu { get; private set; }
    public bool GensetMenyala { get; private set; }
    public bool HujanAktif { get; private set; }
    public int StatusBendera { get; private set; }        // 0 tersimpan, 1 dipegang, 2 dikibaskan
    public bool SedangMembersihkan { get; private set; }

    CrossingController perlintasan;
    PlayerController pemain;
    Camera kamera;
    GameManager manajer;

    // HUD
    Text teksHitungMundur;
    GameObject bannerNotifikasi;
    Text teksNotifikasi;
    readonly Queue<string> antreanNotifikasi = new Queue<string>();
    float timerNotifikasi;
    readonly List<string> laporan = new List<string>();
    Text teksLaporan;
    Image bilahBersih;
    GameObject wadahBersih;
    GameObject areaJoystick;
    GameObject wadahDpad;
    readonly Dictionary<string, bool> dpadDitekan = new Dictionary<string, bool>();

    // panel jeda
    GameObject panelKontrol;
    GameObject panelLaporan;
    GameObject panelUtamaJeda;
    Text labelPalangMode, labelSireneMode, labelGerakMode, labelWaktuMode, labelHujanMode;

    // keadaan
    float timerMatiLampu;
    float timerBersih;
    int kotoranDibersihkan = -1;
    readonly float[] timerKotoranMuncul = new float[6];
    ObjekInteraksi122 sorotanAktif;
    ObjekInteraksi122 ditekanSirene;
    AudioSource sumberPadam;
    AudioSource sumberSapu;
    AudioSource sumberHujan;
    ParticleSystem partikelHujan;
    readonly List<GameObject> genangan = new List<GameObject>();
    Material bahanAspalBasah;
    Renderer rendAspal;
    Material bahanAspalAsli;
    float fogAsli = 320f;
    float waktuMulai;

    static Font FontUI => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    public void Inisialisasi(GameManager manajerRef, CrossingController perlintasanRef, PlayerController pemainRef)
    {
        manajer = manajerRef;
        perlintasan = perlintasanRef;
        pemain = pemainRef;
        kamera = Camera.main;
        waktuMulai = Time.time;
        pemain.batasDunia = 198f;

        PalangOtomatis = PlayerPrefs.GetInt("PalangOtomatis122", 0) == 1;
        SireneModeSaklar = PlayerPrefs.GetInt("SireneSaklar122", 0) == 1;
        HujanAktif = PlayerPrefs.GetInt("Hujan122", 0) == 1;

        Jadwal = gameObject.AddComponent<JadwalKereta122>();
        Jadwal.Inisialisasi(pemain.transform);
        Kendaraan = gameObject.AddComponent<Kendaraan122>();
        Kendaraan.Inisialisasi(perlintasan, Jadwal, pemain.transform);
        Dunia = Stasiun122.Bangun();
        Npc = gameObject.AddComponent<Npc122>();
        Npc.Inisialisasi(Jadwal, perlintasan, pemain.transform, Dunia);

        BangunHud();
        BangunPanelJeda122();
        BangunHujan();
        BangunGenangan();
        SembunyikanHudLama();
        AturModeGerak(PlayerPrefs.GetInt("ModeGerak122", 0) == 1);

        Jadwal.SaatMasukStasiun += (jenis, jalur) =>
        {
            string nama = NamaJenis(jenis);
            Notifikasi($"🚆 {nama} masuk Stasiun Zain — Jalur {jalur}");
            CatatLaporan($"{nama} masuk Jalur {jalur}");
            if (Dunia.PapanInfoStasiun != null) Dunia.PapanInfoStasiun.text = $"KERETA MASUK — JALUR {jalur}";
            Npc.PenumpangNaikTurun(jalur);
        };
        Jadwal.SaatBerangkatStasiun += jenis =>
        {
            string nama = NamaJenis(jenis);
            Notifikasi($"🚆 {nama} berangkat dari Stasiun Zain");
            CatatLaporan($"{nama} berangkat");
            if (Dunia.PapanInfoStasiun != null) Dunia.PapanInfoStasiun.text = "STASIUN ZAIN";
        };
        Jadwal.SaatMelintasPerlintasan += jenis =>
        {
            string nama = NamaJenis(jenis);
            Notifikasi($"🚆 {nama} melintas perlintasan");
            CatatLaporan($"{nama} melintas perlintasan");
            CatatLaporan(perlintasan.TertutupPenuh ? "Palang tertutup tepat waktu" : "Palang terlambat ditutup");
        };
        Jadwal.SaatPeringatanDini += () =>
        {
            Notifikasi("⏰ 5 menit lagi kereta datang — tutup palang sekarang!");
            CatatLaporan("Peringatan 5 menit: kereta datang");
        };
        Jadwal.SaatGerakanStasiun += teks => CatatLaporan(teks);
        Jadwal.SaatBerhentiDarurat += jenis =>
        {
            Notifikasi($"🚩 {NamaJenis(jenis)} berhenti darurat");
            CatatLaporan($"{NamaJenis(jenis)} berhenti darurat (bendera merah)");
        };
        Jadwal.SaatPeringatanBerubah += aktif =>
        {
            if (PalangOtomatis)
            {
                if (aktif) perlintasan.TurunkanPalang();
                else if (!Jadwal.KeretaDiPerlintasan) perlintasan.NaikkanPalang();
            }
        };
        WaktuHariManager.SaatModeBerubah += _ => { PerbaruiLampu(); SegarkanLabelKontrol(); TerapkanCuaca(); };

        sumberPadam = BuatSumber("SuaraPadam", AudioSynth.ListrikPadam(), 0.7f, false);
        sumberSapu = BuatSumber("SuaraSapu", AudioSynth.Sapu(), 0.6f, false);
        timerMatiLampu = Random.Range(180f, 360f);
        PerbaruiLampu();
        TerapkanCuaca();
        CatatLaporan("Tugas dimulai di Stasiun Zain");
        Notifikasi("Selamat bertugas! Pencet objek untuk berinteraksi.");
    }

    static string NamaJenis(string jenis) => jenis == "KRL" ? "KRL Commuter Line" : jenis;

    AudioSource BuatSumber(string nama, AudioClip klip, float volume, bool loop)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(transform, false);
        var a = go.AddComponent<AudioSource>();
        a.clip = klip;
        a.volume = volume;
        a.loop = loop;
        return a;
    }

    string JamGame()
    {
        float detik = (Time.time - waktuMulai) * 6f; // 1 menit nyata = 6 menit game
        int totalMenit = 7 * 60 + Mathf.FloorToInt(detik / 60f);
        return $"{totalMenit / 60 % 24:00}:{totalMenit % 60:00}";
    }

    public void CatatLaporan(string teks)
    {
        laporan.Add($"{JamGame()} {teks}");
        while (laporan.Count > 20) laporan.RemoveAt(0);
        if (teksLaporan != null) teksLaporan.text = string.Join("\n", laporan);
    }

    public IReadOnlyList<string> Laporan => laporan;

    public void Notifikasi(string teks)
    {
        antreanNotifikasi.Enqueue(teks);
    }

    // ---------- HUD ----------
    void SembunyikanHudLama()
    {
        foreach (string nama in new[]
        {
            "TombolPalang", "TombolSirene", "TombolLampu", "TombolMenu",
            "BannerStatus", "TeksStatus", "TeksInfo", "TeksPetunjuk", "TeksJudulKecil",
        })
        {
            var go = CariDiKanvas(nama);
            if (go != null) go.SetActive(false);
        }
    }

    GameObject CariDiKanvas(string nama)
    {
        var canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return null;
        foreach (var t in canvas.GetComponentsInChildren<Transform>(true))
            if (t.gameObject.name == nama) return t.gameObject;
        return null;
    }

    Text BuatTeksHud(Transform induk, string nama, string isi, Vector2 jangkar, Vector2 posisi, Vector2 ukuran, int font, Color warna)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = jangkar;
        rt.anchorMax = jangkar;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posisi;
        rt.sizeDelta = ukuran;
        var teks = go.AddComponent<Text>();
        teks.text = isi;
        teks.font = FontUI;
        teks.fontSize = font;
        teks.color = warna;
        teks.alignment = TextAnchor.MiddleCenter;
        teks.fontStyle = FontStyle.Bold;
        teks.raycastTarget = false;
        var bayangan = go.AddComponent<Shadow>();
        bayangan.effectColor = new Color(0f, 0f, 0f, 0.7f);
        bayangan.effectDistance = new Vector2(1.5f, -1.5f);
        return teks;
    }

    void BangunHud()
    {
        var canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;
        var ct = canvas.transform;

        teksHitungMundur = BuatTeksHud(ct, "HitungMundur122", "",
            new Vector2(0.5f, 1f), new Vector2(0f, -96f), new Vector2(560f, 34f), 21, new Color(1f, 0.95f, 0.8f));

        bannerNotifikasi = new GameObject("BannerNotifikasi122");
        bannerNotifikasi.transform.SetParent(ct, false);
        var brt = bannerNotifikasi.AddComponent<RectTransform>();
        brt.anchorMin = new Vector2(0.5f, 1f);
        brt.anchorMax = new Vector2(0.5f, 1f);
        brt.pivot = new Vector2(0.5f, 0.5f);
        brt.anchoredPosition = new Vector2(0f, -150f);
        brt.sizeDelta = new Vector2(640f, 52f);
        var bimg = bannerNotifikasi.AddComponent<Image>();
        bimg.color = new Color(0.05f, 0.10f, 0.22f, 0.88f);
        bimg.raycastTarget = false;
        teksNotifikasi = BuatTeksHud(bannerNotifikasi.transform, "TeksNotifikasi122", "",
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(620f, 48f), 21, Color.white);
        bannerNotifikasi.SetActive(false);

        wadahBersih = new GameObject("WadahBersih122");
        wadahBersih.transform.SetParent(ct, false);
        var wrt = wadahBersih.AddComponent<RectTransform>();
        wrt.anchorMin = new Vector2(0.5f, 0.5f);
        wrt.anchorMax = new Vector2(0.5f, 0.5f);
        wrt.anchoredPosition = new Vector2(0f, -140f);
        wrt.sizeDelta = new Vector2(240f, 16f);
        var latar = wadahBersih.AddComponent<Image>();
        latar.color = new Color(0f, 0f, 0f, 0.55f);
        latar.raycastTarget = false;
        var bilahGo = new GameObject("BilahBersih122");
        bilahGo.transform.SetParent(wadahBersih.transform, false);
        var brt2 = bilahGo.AddComponent<RectTransform>();
        brt2.anchorMin = Vector2.zero;
        brt2.anchorMax = Vector2.one;
        brt2.offsetMin = new Vector2(2f, 2f);
        brt2.offsetMax = new Vector2(-2f, -2f);
        bilahBersih = bilahGo.AddComponent<Image>();
        bilahBersih.color = new Color(0.3f, 0.85f, 0.4f, 0.95f);
        bilahBersih.type = Image.Type.Filled;
        bilahBersih.fillMethod = Image.FillMethod.Horizontal;
        bilahBersih.raycastTarget = false;
        wadahBersih.SetActive(false);

        var joystick = FindFirstObjectByType<VirtualJoystick>();
        areaJoystick = joystick != null ? joystick.gameObject : CariDiKanvas("JoystickLatar");
        BangunDpad(ct);
    }

    void BangunDpad(Transform ct)
    {
        wadahDpad = new GameObject("WadahDpad122");
        wadahDpad.transform.SetParent(ct, false);
        var rt = wadahDpad.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(150f, 150f);
        rt.sizeDelta = new Vector2(280f, 280f);

        BuatTombolDpad("maju", "MAJU", new Vector2(0f, 92f));
        BuatTombolDpad("mundur", "MUNDUR", new Vector2(0f, -92f));
        BuatTombolDpad("kiri", "KIRI", new Vector2(-92f, 0f));
        BuatTombolDpad("kanan", "KANAN", new Vector2(92f, 0f));
        wadahDpad.SetActive(false);
    }

    void BuatTombolDpad(string kunci, string label, Vector2 posisi)
    {
        var go = new GameObject("Dpad" + kunci);
        go.transform.SetParent(wadahDpad.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posisi;
        rt.sizeDelta = new Vector2(88f, 88f);
        var img = go.AddComponent<Image>();
        img.color = new Color(0.10f, 0.18f, 0.32f, 0.85f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        BuatTeksHud(go.transform, "Label", label, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(88f, 40f), 17, Color.white);
        var pemicu = go.AddComponent<EventTrigger>();
        var masuk = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
        masuk.callback.AddListener(_ => dpadDitekan[kunci] = true);
        pemicu.triggers.Add(masuk);
        var keluar = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        keluar.callback.AddListener(_ => dpadDitekan[kunci] = false);
        pemicu.triggers.Add(keluar);
        var keluar2 = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        keluar2.callback.AddListener(_ => dpadDitekan[kunci] = false);
        pemicu.triggers.Add(keluar2);
        dpadDitekan[kunci] = false;
    }

    public void AturModeGerak(bool tombolArah)
    {
        pemain.ModeTombolArah = tombolArah;
        if (areaJoystick != null) areaJoystick.SetActive(!tombolArah);
        if (wadahDpad != null) wadahDpad.SetActive(tombolArah);
        PlayerPrefs.SetInt("ModeGerak122", tombolArah ? 1 : 0);
        PlayerPrefs.Save();
        SegarkanLabelKontrol();
    }

    // ---------- Panel jeda: Kontrol + Laporan ----------
    void BangunPanelJeda122()
    {
        var overlay = CariDiKanvas("JedaOverlay121");
        panelUtamaJeda = CariDiKanvas("JedaUtama121");
        if (overlay == null || panelUtamaJeda == null) return;

        var rtUtama = panelUtamaJeda.GetComponent<RectTransform>();
        rtUtama.offsetMin = new Vector2(-260f, -352f);
        rtUtama.offsetMax = new Vector2(260f, 352f);
        var keluar = CariDiKanvas("JedaKeluar121");
        if (keluar != null)
        {
            var rtK = keluar.GetComponent<RectTransform>();
            rtK.anchoredPosition = new Vector2(0f, -276f);
            rtK.sizeDelta = new Vector2(380f, 50f);
        }
        var kaki = CariDiKanvas("KakiJeda121");
        if (kaki != null)
        {
            kaki.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -324f);
            var teksKaki = kaki.GetComponent<Text>();
            if (teksKaki != null) teksKaki.text = "Indonesia Railway Simulator — Tahap 1.2.2";
        }
        BuatTombolPanel(panelUtamaJeda.transform, "JedaKontrol122", "KONTROL & CUACA", new Vector2(0f, -172f), new Vector2(380f, 50f), () =>
        {
            panelUtamaJeda.SetActive(false);
            panelKontrol.SetActive(true);
            SegarkanLabelKontrol();
        });
        BuatTombolPanel(panelUtamaJeda.transform, "JedaLaporan122", "LAPORAN", new Vector2(0f, -228f), new Vector2(380f, 50f), () =>
        {
            panelUtamaJeda.SetActive(false);
            panelLaporan.SetActive(true);
            if (teksLaporan != null) teksLaporan.text = string.Join("\n", laporan);
        });

        panelKontrol = BuatPanel(overlay.transform, "JedaKontrolPanel122", new Vector2(-330f, -330f), new Vector2(330f, 330f));
        BuatTeksPanel(panelKontrol.transform, "JudulKontrol122", "KONTROL & CUACA", new Vector2(0f, 282f), 30);
        labelPalangMode = BuatTombolLabel(panelKontrol.transform, "PalangMode122", new Vector2(0f, 222f), () =>
        {
            PalangOtomatis = !PalangOtomatis;
            PlayerPrefs.SetInt("PalangOtomatis122", PalangOtomatis ? 1 : 0);
            PlayerPrefs.Save();
            SegarkanLabelKontrol();
        });
        labelSireneMode = BuatTombolLabel(panelKontrol.transform, "SireneMode122", new Vector2(0f, 162f), () =>
        {
            AturSireneMode(!SireneModeSaklar);
        });
        labelGerakMode = BuatTombolLabel(panelKontrol.transform, "GerakMode122", new Vector2(0f, 102f), () =>
        {
            AturModeGerak(!pemain.ModeTombolArah);
        });
        labelWaktuMode = BuatTeksPanel(panelKontrol.transform, "LabelWaktu122", "Waktu: Senja", new Vector2(0f, 48f), 22);
        BuatTombolPanel(panelKontrol.transform, "WaktuSiang122", "SIANG", new Vector2(-170f, 4f), new Vector2(150f, 50f), () => WaktuHariManager.PilihMode(0));
        BuatTombolPanel(panelKontrol.transform, "WaktuSenja122", "SENJA", new Vector2(0f, 4f), new Vector2(150f, 50f), () => WaktuHariManager.PilihMode(1));
        BuatTombolPanel(panelKontrol.transform, "WaktuMalam122", "MALAM", new Vector2(170f, 4f), new Vector2(150f, 50f), () => WaktuHariManager.PilihMode(2));
        labelHujanMode = BuatTombolLabel(panelKontrol.transform, "HujanMode122", new Vector2(0f, -62f), () =>
        {
            AturHujan(!HujanAktif);
        });
        BuatTeksPanel(panelKontrol.transform, "PetunjukKontrol122",
            "Palang & sirene dioperasikan dengan memencet\nsaklar di panel pos atau palang fisiknya.\nPencet bangku untuk duduk, kotoran untuk membersihkan,\ngenset saat mati lampu, bendera merah untuk darurat.",
            new Vector2(0f, -150f), 19);
        BuatTombolPanel(panelKontrol.transform, "TutupKontrol122", "TUTUP", new Vector2(0f, -262f), new Vector2(220f, 50f), () =>
        {
            panelKontrol.SetActive(false);
            panelUtamaJeda.SetActive(true);
        });

        panelLaporan = BuatPanel(overlay.transform, "JedaLaporanPanel122", new Vector2(-330f, -330f), new Vector2(330f, 330f));
        BuatTeksPanel(panelLaporan.transform, "JudulLaporan122", "LAPORAN STASIUN ZAIN", new Vector2(0f, 282f), 28);
        teksLaporan = BuatTeksPanel(panelLaporan.transform, "IsiLaporan122", "", new Vector2(0f, 20f), 19);
        teksLaporan.alignment = TextAnchor.UpperLeft;
        var rtL = teksLaporan.GetComponent<RectTransform>();
        rtL.sizeDelta = new Vector2(600f, 480f);
        BuatTombolPanel(panelLaporan.transform, "TutupLaporan122", "TUTUP", new Vector2(0f, -262f), new Vector2(220f, 50f), () =>
        {
            panelLaporan.SetActive(false);
            panelUtamaJeda.SetActive(true);
        });

        panelKontrol.SetActive(false);
        panelLaporan.SetActive(false);
        SegarkanLabelKontrol();
    }

    GameObject BuatPanel(Transform induk, string nama, Vector2 min, Vector2 max)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.offsetMin = min;
        rt.offsetMax = max;
        var img = go.AddComponent<Image>();
        img.color = new Color(0.05f, 0.09f, 0.18f, 0.97f);
        return go;
    }

    Text BuatTeksPanel(Transform induk, string nama, string isi, Vector2 posisi, int font)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posisi;
        rt.sizeDelta = new Vector2(600f, 120f);
        var teks = go.AddComponent<Text>();
        teks.text = isi;
        teks.font = FontUI;
        teks.fontSize = font;
        teks.color = Color.white;
        teks.alignment = TextAnchor.MiddleCenter;
        teks.fontStyle = FontStyle.Bold;
        teks.raycastTarget = false;
        return teks;
    }

    Button BuatTombolPanel(Transform induk, string nama, string label, Vector2 posisi, Vector2 ukuran, UnityEngine.Events.UnityAction aksi)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posisi;
        rt.sizeDelta = ukuran;
        var img = go.AddComponent<Image>();
        img.color = new Color(0.12f, 0.24f, 0.42f, 0.95f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(aksi);
        var teks = BuatTeksPanel(go.transform, "Label", label, Vector2.zero, 23);
        teks.GetComponent<RectTransform>().sizeDelta = ukuran;
        return btn;
    }

    Text BuatTombolLabel(Transform induk, string nama, Vector2 posisi, UnityEngine.Events.UnityAction aksi)
    {
        var btn = BuatTombolPanel(induk, nama, "", posisi, new Vector2(520f, 52f), aksi);
        return btn.GetComponentInChildren<Text>();
    }

    void SegarkanLabelKontrol()
    {
        if (labelPalangMode != null) labelPalangMode.text = "Palang: " + (PalangOtomatis ? "OTOMATIS" : "MANUAL");
        if (labelSireneMode != null) labelSireneMode.text = "Sirene: " + (SireneModeSaklar ? "SAKLAR" : "TAHAN");
        if (labelGerakMode != null) labelGerakMode.text = "Gerak: " + (pemain.ModeTombolArah ? "TOMBOL ARAH" : "JOYSTICK");
        if (labelWaktuMode != null) labelWaktuMode.text = "Waktu: " + WaktuHariManager.NamaMode(WaktuHariManager.ModeAktif);
        if (labelHujanMode != null) labelHujanMode.text = "Hujan: " + (HujanAktif ? "AKTIF" : "MATI");
    }

    // ---------- Hujan ----------
    void BangunHujan()
    {
        var go = new GameObject("Hujan122");
        go.transform.SetParent(transform, false);
        partikelHujan = go.AddComponent<ParticleSystem>();
        var utama = partikelHujan.main;
        utama.loop = true;
        utama.startLifetime = 1.1f;
        utama.startSpeed = 0f;
        utama.startSize = 0.07f;
        utama.startColor = new Color(0.75f, 0.82f, 0.95f, 0.55f);
        utama.maxParticles = 3000;
        utama.simulationSpace = ParticleSystemSimulationSpace.World;
        var emisi = partikelHujan.emission;
        emisi.rateOverTime = 1200f;
        var bentuk = partikelHujan.shape;
        bentuk.shapeType = ParticleSystemShapeType.Box;
        bentuk.scale = new Vector3(36f, 0.5f, 36f);
        var kecepatan = partikelHujan.velocityOverLifetime;
        kecepatan.enabled = true;
        kecepatan.y = -16f;
        kecepatan.x = 1.2f;
        var rend = go.GetComponent<ParticleSystemRenderer>();
        rend.renderMode = ParticleSystemRenderMode.Stretch;
        rend.lengthScale = 3.2f;
        rend.material = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
        rend.material.color = new Color(0.75f, 0.82f, 0.95f, 0.5f);
        partikelHujan.Stop();

        sumberHujan = BuatSumber("SuaraHujan", AudioSynth.Hujan(), 0f, true);
        sumberHujan.Play();

        var aspalGo = GameObject.Find("JalanAspal");
        if (aspalGo != null)
        {
            rendAspal = aspalGo.GetComponent<Renderer>();
            if (rendAspal != null)
            {
                bahanAspalAsli = rendAspal.sharedMaterial;
                bahanAspalBasah = new Material(bahanAspalAsli);
                bahanAspalBasah.SetFloat("_Smoothness", 0.88f);
                bahanAspalBasah.color = bahanAspalAsli.color * 0.72f;
            }
        }
        fogAsli = RenderSettings.fogEndDistance;
    }

    void BangunGenangan()
    {
        var bahanGenangan = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        bahanGenangan.color = new Color(0.10f, 0.14f, 0.22f);
        bahanGenangan.SetFloat("_Metallic", 0.1f);
        bahanGenangan.SetFloat("_Smoothness", 0.95f);
        var posisi = new[]
        {
            new Vector3(1.6f, 0.045f, 14f), new Vector3(-1.8f, 0.045f, -16f), new Vector3(0.8f, 0.045f, 26f),
            new Vector3(-1.2f, 0.045f, -28f), new Vector3(4.3f, 0.15f, 6f), new Vector3(-4.3f, 0.15f, -9f),
            new Vector3(152f, 0.57f, 3.2f), new Vector3(168f, 0.57f, -9.6f),
        };
        foreach (var p in posisi)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "Genangan";
            go.transform.SetParent(transform, false);
            go.transform.position = p;
            go.transform.localScale = new Vector3(1.6f, 0.012f, 1.1f);
            go.GetComponent<MeshRenderer>().sharedMaterial = bahanGenangan;
            Object.Destroy(go.GetComponent<CapsuleCollider>());
            go.SetActive(false);
            genangan.Add(go);
        }
    }

    public void AturHujan(bool aktif)
    {
        HujanAktif = aktif;
        PlayerPrefs.SetInt("Hujan122", aktif ? 1 : 0);
        PlayerPrefs.Save();
        TerapkanCuaca();
        SegarkanLabelKontrol();
    }

    void TerapkanCuaca()
    {
        if (partikelHujan == null) return;
        int preset = GraphicsSettingsManager.PresetTersimpan;
        float[] laju = { 250f, 700f, 1400f, 2400f };
        var emisi = partikelHujan.emission;
        emisi.rateOverTime = laju[Mathf.Clamp(preset, 0, 3)];
        if (HujanAktif) partikelHujan.Play(); else partikelHujan.Stop();
        if (sumberHujan != null) sumberHujan.volume = HujanAktif ? 0.45f : 0f;
        Kendaraan.HujanAktif = HujanAktif;
        if (rendAspal != null && bahanAspalBasah != null)
            rendAspal.material = HujanAktif ? bahanAspalBasah : bahanAspalAsli;
        foreach (var g in genangan) g.SetActive(HujanAktif);
        RenderSettings.fogEndDistance = HujanAktif ? 170f : fogAsli;
        PerbaruiLampu();
    }

    // ---------- Lampu & listrik ----------
    bool ListrikNyala => !MatiLampu || GensetMenyala;

    void PerbaruiLampu()
    {
        bool gelap = WaktuHariManager.GelapAktif;
        bool nyala = ListrikNyala;
        float intensitasPeron = nyala && gelap ? (WaktuHariManager.MalamAktif ? 2.4f : 1.6f) : 0f;
        foreach (var l in Dunia.LampuPeron) if (l != null) l.intensity = intensitasPeron;
        foreach (var l in Dunia.LampuJalan) if (l != null) l.intensity = intensitasPeron;
        if (Dunia.LampuPos != null) Dunia.LampuPos.intensity = nyala ? (gelap ? 1.5f : 0.7f) : 0f;
        AturEmisi(Dunia.BahanKepalaLampuPeron, nyala && gelap ? 2.2f : 0f);
        AturEmisi(Dunia.BahanKepalaLampuJalan, nyala && gelap ? 2.2f : 0f);
        AturEmisi(Dunia.BahanJendelaStasiun, nyala && gelap ? 1.6f : 0f);
        AturEmisi(Dunia.BahanLampuGenset, GensetMenyala ? 2.4f : 0f);
        perlintasan.ListrikAktif = nyala;
        PerbaruiSaklarVisual();
    }

    static void AturEmisi(Material m, float faktor)
    {
        if (m == null) return;
        m.SetColor("_EmissionColor", m.color * faktor);
    }

    void PerbaruiSaklarVisual()
    {
        bool palangTurun = perlintasan.Status == CrossingController.StatusPalang.Tertutup ||
                           perlintasan.Status == CrossingController.StatusPalang.Menurun;
        if (Dunia.TuasPalang != null)
            Dunia.TuasPalang.localRotation = Quaternion.Euler(palangTurun ? 24f : -24f, 0f, 0f);
        if (Dunia.TuasSirene != null)
            Dunia.TuasSirene.localRotation = Quaternion.Euler(SireneManualAktif ? 24f : -24f, 0f, 0f);
        AturEmisi(Dunia.BahanLampuSaklarPalang, ListrikNyala && palangTurun ? 2.4f : 0f);
        AturEmisi(Dunia.BahanLampuSaklarSirene, ListrikNyala && SireneManualAktif ? 2.4f : 0f);
    }

    void PicuMatiLampu()
    {
        MatiLampu = true;
        GensetMenyala = false;
        if (Dunia.SumberGenset != null) Dunia.SumberGenset.Stop();
        sumberPadam.Play();
        AturSireneManual(false);
        Notifikasi("⚡ MATI LAMPU! Nyalakan genset di samping pos");
        CatatLaporan("Mati lampu");
        PerbaruiLampu();
    }

    void PulihkanListrik(bool lewatGenset)
    {
        if (lewatGenset)
        {
            GensetMenyala = true;
            if (Dunia.SumberGenset != null) Dunia.SumberGenset.Play();
            StartCoroutine(KedipPulih());
            Notifikasi("⚡ Genset menyala — listrik pulih");
            CatatLaporan("Genset menyala");
        }
        else
        {
            MatiLampu = false;
            PerbaruiLampu();
            Notifikasi("⚡ Listrik utama pulih");
            CatatLaporan("Listrik utama pulih");
        }
    }

    IEnumerator KedipPulih()
    {
        for (int i = 0; i < 5; i++)
        {
            foreach (var l in Dunia.LampuPeron) if (l != null) l.intensity = i % 2 == 0 ? 0f : 1.8f;
            foreach (var l in Dunia.LampuJalan) if (l != null) l.intensity = i % 2 == 0 ? 0f : 1.8f;
            yield return new WaitForSeconds(0.22f);
        }
        PerbaruiLampu();
    }

    // ---------- Aksi objek ----------
    public void PencetObjek(string id)
    {
        if (id == "palang")
        {
            perlintasan.kecepatanPalang = ListrikNyala ? 30f : 11f; // engkol manual saat mati lampu
            if (perlintasan.Status == CrossingController.StatusPalang.Terbuka ||
                perlintasan.Status == CrossingController.StatusPalang.Menaik)
                perlintasan.TurunkanPalang();
            else
                perlintasan.NaikkanPalang();
            PerbaruiSaklarVisual();
        }
        else if (id == "sirene")
        {
            if (!ListrikNyala)
            {
                // sirene engkol lemah saat mati lampu
                StartCoroutine(SireneEngkol());
            }
            else if (SireneModeSaklar)
            {
                AturSireneManual(!SireneManualAktif);
            }
            else
            {
                AturSireneManual(true);
            }
        }
        else if (id.StartsWith("bangku:"))
        {
            int idx = int.Parse(id.Substring(7));
            if (pemain.Duduk) pemain.Berdiri();
            else if (idx < Dunia.Bangku.Count)
                pemain.DudukDi(Dunia.Bangku[idx].posisi, Dunia.Bangku[idx].rotasi);
        }
        else if (id.StartsWith("kotoran:"))
        {
            int idx = int.Parse(id.Substring(8));
            MulaiMembersihkan(idx);
        }
        else if (id == "genset")
        {
            if (MatiLampu && !GensetMenyala) PulihkanListrik(true);
            else if (GensetMenyala)
            {
                GensetMenyala = false;
                MatiLampu = false;
                if (Dunia.SumberGenset != null) Dunia.SumberGenset.Stop();
                PerbaruiLampu();
                Notifikasi("Genset mati — listrik utama normal");
                CatatLaporan("Genset dimatikan");
            }
            else PulihkanListrik(true);
        }
        else if (id == "panelListrik")
        {
            if (MatiLampu && !GensetMenyala) PulihkanListrik(false);
        }
        else if (id == "bendera")
        {
            PencetBendera();
        }
    }

    public void LepasObjek(string id)
    {
        if (id == "sirene" && !SireneModeSaklar && ListrikNyala)
            AturSireneManual(false);
    }

    public void AturSireneMode(bool saklar)
    {
        SireneModeSaklar = saklar;
        PlayerPrefs.SetInt("SireneSaklar122", saklar ? 1 : 0);
        PlayerPrefs.Save();
        if (!saklar) AturSireneManual(false);
        SegarkanLabelKontrol();
    }

    void AturSireneManual(bool aktif)
    {
        SireneManualAktif = aktif;
        perlintasan.AturSireneManual(aktif);
        PerbaruiSaklarVisual();
    }

    IEnumerator SireneEngkol()
    {
        perlintasan.AturSireneManual(true, 0.22f);
        yield return new WaitForSeconds(2.5f);
        if (!SireneManualAktif) perlintasan.AturSireneManual(false);
    }

    void PencetBendera()
    {
        if (StatusBendera == 0)
        {
            StatusBendera = 1;
            Dunia.BenderaAkar.transform.SetParent(pemain.transform, false);
            Dunia.BenderaAkar.transform.localPosition = new Vector3(0.5f, 1.15f, 0.25f);
            Dunia.BenderaAkar.transform.localRotation = Quaternion.Euler(0f, 0f, -8f);
            Notifikasi("🚩 Bendera merah dipegang — pencet lagi untuk mengibaskan");
        }
        else if (StatusBendera == 1)
        {
            StatusBendera = 2;
            Jadwal.AturBerhentiDarurat(true);
            Notifikasi("🚩 Bendera merah dikibaskan — kereta berhenti darurat");
            CatatLaporan("Bendera merah dikibaskan");
        }
        else
        {
            StatusBendera = 0;
            Jadwal.AturBerhentiDarurat(false);
            Dunia.BenderaAkar.transform.SetParent(Dunia.BenderaDinding, false);
            Dunia.BenderaAkar.transform.localPosition = Vector3.zero;
            Dunia.BenderaAkar.transform.localRotation = Quaternion.identity;
            Notifikasi("Bendera diturunkan — kereta jalan lagi");
            CatatLaporan("Bendera merah diturunkan");
        }
    }

    void MulaiMembersihkan(int idx)
    {
        if (SedangMembersihkan || idx >= Dunia.Kotoran.Count) return;
        if (!Dunia.Kotoran[idx].akar.activeSelf) return;
        SedangMembersihkan = true;
        kotoranDibersihkan = idx;
        timerBersih = 0f;
        pemain.MulaiMenyapu(2f);
        sumberSapu.Play();
        if (wadahBersih != null) wadahBersih.SetActive(true);
    }

    // ---------- Update ----------
    void Update()
    {
        float dt = Time.deltaTime;
        if (kamera == null) kamera = Camera.main;

        // hitung mundur kereta
        if (teksHitungMundur != null)
        {
            float eta = Mathf.Max(0f, Jadwal.HitungMundur);
            int menit = Mathf.FloorToInt(eta / 60f);
            int detik = Mathf.FloorToInt(eta % 60f);
            teksHitungMundur.text = $"🚆 Kereta berikutnya: {NamaJenis(Jadwal.JenisBerikutnya)} — {menit:00}:{detik:00}";
        }

        // notifikasi bergantian
        if (bannerNotifikasi != null)
        {
            if (timerNotifikasi > 0f)
            {
                timerNotifikasi -= dt;
                if (timerNotifikasi <= 0f) bannerNotifikasi.SetActive(false);
            }
            else if (antreanNotifikasi.Count > 0)
            {
                teksNotifikasi.text = antreanNotifikasi.Dequeue();
                bannerNotifikasi.SetActive(true);
                timerNotifikasi = 4f;
            }
        }

        // D-pad → input pemain
        if (pemain.ModeTombolArah)
        {
            float x = (dpadDitekan["kanan"] ? 1f : 0f) - (dpadDitekan["kiri"] ? 1f : 0f);
            float y = (dpadDitekan["maju"] ? 1f : 0f) - (dpadDitekan["mundur"] ? 1f : 0f);
            pemain.InputTombolArah = new Vector2(x, y);
        }

        // tanda KERETA DATANG + bel perlintasan
        PerbaruiTanda();
        perlintasan.AturPeringatan(Jadwal.PeringatanAktif && ListrikNyala);
        PerbaruiSaklarVisual();

        // mati lampu acak
        if (!MatiLampu)
        {
            timerMatiLampu -= dt;
            if (timerMatiLampu <= 0f)
            {
                PicuMatiLampu();
                timerMatiLampu = Random.Range(180f, 360f);
            }
        }

        // membersihkan
        if (SedangMembersihkan)
        {
            timerBersih += dt;
            if (bilahBersih != null) bilahBersih.fillAmount = Mathf.Clamp01(timerBersih / 2f);
            if (timerBersih >= 2f)
            {
                SedangMembersihkan = false;
                if (kotoranDibersihkan >= 0 && kotoranDibersihkan < Dunia.Kotoran.Count)
                {
                    Dunia.Kotoran[kotoranDibersihkan].akar.SetActive(false);
                    timerKotoranMuncul[kotoranDibersihkan] = Random.Range(180f, 300f);
                }
                if (wadahBersih != null) wadahBersih.SetActive(false);
            }
        }
        for (int i = 0; i < Dunia.Kotoran.Count; i++)
        {
            if (!Dunia.Kotoran[i].akar.activeSelf)
            {
                timerKotoranMuncul[i] -= dt;
                if (timerKotoranMuncul[i] <= 0f) Dunia.Kotoran[i].akar.SetActive(true);
            }
        }

        // hujan mengikuti pemain
        if (partikelHujan != null && HujanAktif)
            partikelHujan.transform.position = pemain.transform.position + Vector3.up * 13f;

        // kibasan bendera
        if (StatusBendera == 2 && Dunia.BenderaAkar != null)
        {
            float kibas = Mathf.Sin(Time.time * 7f) * 26f;
            Dunia.BenderaAkar.transform.localRotation = Quaternion.Euler(0f, 0f, -8f + kibas);
        }
        if (Dunia.BahanBendera != null)
            AturEmisi(Dunia.BahanBendera, WaktuHariManager.MalamAktif ? 0.7f : 0.25f);

        PerbaruiSorotan();
        PerbaruiSentuhan();
    }

    void PerbaruiTanda()
    {
        bool cepat = Jadwal.PeringatanAktif || Jadwal.KeretaDiPerlintasan;
        bool pelan = Jadwal.PeringatanDiniAktif && !cepat;
        bool nyala = ListrikNyala;
        float fase = cepat ? (Mathf.FloorToInt(Time.time / 0.45f) % 2) : (Mathf.FloorToInt(Time.time / 1.2f) % 2);
        bool tampil = nyala && (cepat || pelan) && fase == 0;
        if (Dunia.TeksTanda != null)
        {
            Dunia.TeksTanda.gameObject.SetActive(tampil);
            Dunia.TeksTandaBelakang.gameObject.SetActive(tampil);
        }
        AturEmisi(Dunia.BahanPanelTanda, nyala && (cepat || pelan) ? 0.35f : 0f);
        AturEmisi(Dunia.BahanLampuTandaKiri, nyala && (cepat || pelan) && fase == 0 ? 2.6f : 0f);
        AturEmisi(Dunia.BahanLampuTandaKanan, nyala && (cepat || pelan) && fase == 1 ? 2.6f : 0f);
    }

    void PerbaruiSorotan()
    {
        ObjekInteraksi122 terdekat = null;
        float jarakMin = float.MaxValue;
        Vector3 pp = pemain.transform.position;
        foreach (var oi in Dunia.Interaksi)
        {
            if (oi == null || !oi.gameObject.activeInHierarchy) continue;
            float d = Vector3.Distance(pp, oi.transform.position);
            if (d <= oi.JarakInteraksi && d < jarakMin)
            {
                jarakMin = d;
                terdekat = oi;
            }
        }
        if (sorotanAktif != terdekat)
        {
            if (sorotanAktif != null && sorotanAktif.BahanSorotan != null)
                sorotanAktif.BahanSorotan.SetColor("_EmissionColor", Color.black);
            sorotanAktif = terdekat;
        }
        if (sorotanAktif != null && sorotanAktif.BahanSorotan != null)
        {
            float denyut = 0.35f + 0.25f * Mathf.Sin(Time.time * 5f);
            sorotanAktif.BahanSorotan.SetColor("_EmissionColor", new Color(1f, 0.85f, 0.4f) * denyut);
        }
    }

    void PerbaruiSentuhan()
    {
        if (kamera == null) return;
        bool ditekan = false;
        bool dilepas = false;
        Vector2 posisiLayar = Vector2.zero;
        if (Input.touchCount > 0)
        {
            var sentuh = Input.GetTouch(0);
            posisiLayar = sentuh.position;
            ditekan = sentuh.phase == TouchPhase.Began;
            dilepas = sentuh.phase == TouchPhase.Ended || sentuh.phase == TouchPhase.Canceled;
            if (ditekan && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(sentuh.fingerId)) return;
        }
        else
        {
            posisiLayar = Input.mousePosition;
            ditekan = Input.GetMouseButtonDown(0);
            dilepas = Input.GetMouseButtonUp(0);
            if (ditekan && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        }

        if (ditekan)
        {
            var sinar = kamera.ScreenPointToRay(posisiLayar);
            if (Physics.Raycast(sinar, out var kena, 30f))
            {
                var oi = kena.collider.GetComponentInParent<ObjekInteraksi122>();
                if (oi != null)
                {
                    float d = Vector3.Distance(pemain.transform.position, oi.transform.position);
                    if (d <= oi.JarakInteraksi + 0.6f)
                    {
                        if (oi.Id == "sirene") ditekanSirene = oi;
                        PencetObjek(oi.Id);
                    }
                }
            }
        }
        if (dilepas && ditekanSirene != null)
        {
            LepasObjek("sirene");
            ditekanSirene = null;
        }
    }

    // ---------- API untuk uji ----------
    public void PaksaMatiLampu() { if (!MatiLampu) PicuMatiLampu(); }
    public bool TandaAktif => Dunia.TeksTanda != null && Dunia.TeksTanda.gameObject.activeSelf;
    public bool LampuPeronNyala => Dunia.LampuPeron.Count > 0 && Dunia.LampuPeron[0].intensity > 0f;
    public bool PartikelHujanAktif => partikelHujan != null && partikelHujan.isPlaying;
    public float VolumeHujan => sumberHujan != null ? sumberHujan.volume : 0f;
}
