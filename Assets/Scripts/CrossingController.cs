// CrossingController.cs — Palang pintu (2 sisi), lampu peringatan merah berkedip, bel, sirene.
using UnityEngine;

public class CrossingController : MonoBehaviour
{
    [Header("Palang")]
    public Transform[] porosPalang;          // pivot lengan palang
    public float sudutTurun = 0f;            // horizontal (menutup)
    public float sudutNaik = -82f;           // tegak (terbuka)
    public float kecepatanPalang = 30f;      // derajat/detik (82° ≈ 2,7 dtk turun/naik, 1.2.2)

    [Header("Lampu peringatan")]
    public Renderer[] lampuKiri;             // material emisi diatur
    public Renderer[] lampuKanan;
    public Light[] cahayaLampu;
    public float periodeKedip = 0.55f;

    [Header("Suara")]
    public AudioSource sumberBel;
    public AudioSource sumberSirene;

    public bool PalangTurun { get; private set; }
    public bool PeringatanAktif { get; private set; }
    public bool SireneAktif { get; private set; }

    // 1.2.2 — saat mati lampu: lampu, bel, dan sirene panel padam (palang tetap bisa diengkol).
    bool listrikAktif = true;
    public bool ListrikAktif
    {
        get => listrikAktif;
        set
        {
            if (listrikAktif == value) return;
            listrikAktif = value;
            if (!value)
            {
                AturLampu(false, false);
                if (sumberBel != null) sumberBel.Stop();
                if (sumberSirene != null) sumberSirene.Stop();
                SireneAktif = false;
            }
            else if (PeringatanAktif)
            {
                if (sumberBel != null && !sumberBel.isPlaying) sumberBel.Play();
            }
        }
    }

    // 1.2.2 — status palang untuk kontrol manual & HUD.
    public enum StatusPalang { Terbuka, Menurun, Tertutup, Menaik }
    public StatusPalang Status
    {
        get
        {
            bool bergerak = !Mathf.Approximately(sudutSekarang, targetSudut);
            if (bergerak) return targetSudut == sudutTurun ? StatusPalang.Menurun : StatusPalang.Menaik;
            return Mathf.Approximately(sudutSekarang, sudutTurun) ? StatusPalang.Tertutup : StatusPalang.Terbuka;
        }
    }
    public bool TertutupPenuh => Status == StatusPalang.Tertutup;
    public bool TerbukaPenuh => Status == StatusPalang.Terbuka;
    public bool SedangBergerak => Status == StatusPalang.Menurun || Status == StatusPalang.Menaik;
    public float SudutSekarang => sudutSekarang;
    public string NamaStatus => Status switch
    {
        StatusPalang.Terbuka => "TERBUKA",
        StatusPalang.Menurun => "MENURUN",
        StatusPalang.Tertutup => "TERTUTUP",
        _ => "MENAIK",
    };

    float sudutSekarang;
    float targetSudut;
    float timerKedip;
    bool faseKedip;

    static readonly int WarnaEmisi = Shader.PropertyToID("_EmissionColor");

    void Start()
    {
        sudutSekarang = sudutNaik;
        targetSudut = sudutNaik;
        TerapkanSudut();
        if (sumberBel != null) { sumberBel.clip = AudioSynth.BelPerlintasan(); sumberBel.loop = true; }
        if (sumberSirene != null) { sumberSirene.clip = AudioSynth.Sirene(); sumberSirene.loop = true; }
        AturLampu(false, false);
    }

    void Update()
    {
        // animasi palang
        if (!Mathf.Approximately(sudutSekarang, targetSudut))
        {
            sudutSekarang = Mathf.MoveTowards(sudutSekarang, targetSudut, kecepatanPalang * Time.deltaTime);
            TerapkanSudut();
        }

        // kedip lampu bergantian: saat peringatan aktif, palang bergerak, atau palang tertutup (1.2.2)
        bool lampuBerkedip = listrikAktif && (PeringatanAktif || SedangBergerak || TertutupPenuh);
        if (lampuBerkedip)
        {
            timerKedip += Time.deltaTime;
            if (timerKedip >= periodeKedip)
            {
                timerKedip = 0f;
                faseKedip = !faseKedip;
                AturLampu(faseKedip, !faseKedip);
            }
        }
        else if (faseKedip || timerKedip != 0f)
        {
            timerKedip = 0f;
            faseKedip = false;
            AturLampu(false, false);
        }
    }

    void TerapkanSudut()
    {
        if (porosPalang == null) return;
        foreach (var p in porosPalang)
            if (p != null) p.localRotation = Quaternion.Euler(0f, 0f, sudutSekarang);
    }

    void AturLampu(bool kiri, bool kanan)
    {
        AturKelompok(lampuKiri, kiri);
        AturKelompok(lampuKanan, kanan);
        if (cahayaLampu != null)
            for (int i = 0; i < cahayaLampu.Length; i++)
                if (cahayaLampu[i] != null)
                    cahayaLampu[i].intensity = (i % 2 == 0 ? kiri : kanan) ? 2.2f : 0f;
    }

    void AturKelompok(Renderer[] kelompok, bool menyala)
    {
        if (kelompok == null) return;
        foreach (var r in kelompok)
        {
            if (r == null) continue;
            var m = r.material;
            m.EnableKeyword("_EMISSION");
            m.SetColor(WarnaEmisi, menyala ? new Color(3.2f, 0.15f, 0.1f) : new Color(0.12f, 0.02f, 0.02f));
            m.color = menyala ? new Color(1f, 0.25f, 0.2f) : new Color(0.35f, 0.08f, 0.08f);
        }
    }

    public void TurunkanPalang() { PalangTurun = true; targetSudut = sudutTurun; }
    public void NaikkanPalang() { PalangTurun = false; targetSudut = sudutNaik; }
    public void AlihPalang() { if (PalangTurun) NaikkanPalang(); else TurunkanPalang(); }

    public void AturPeringatan(bool aktif)
    {
        if (PeringatanAktif == aktif) return;
        PeringatanAktif = aktif;
        timerKedip = 0f;
        faseKedip = true;
        if (aktif && listrikAktif)
        {
            AturLampu(true, false);
            if (sumberBel != null && !sumberBel.isPlaying) sumberBel.Play();
        }
        else
        {
            if (!SedangBergerak && !TertutupPenuh) AturLampu(false, false);
            if (sumberBel != null) sumberBel.Stop();
        }
    }

    public void AturSirene(bool aktif) => AturSireneManual(aktif);

    // Sirene manual 1.2.2 (saklar panel pos / tahan). volume < 1 untuk sirene engkol saat mati lampu.
    public void AturSireneManual(bool aktif, float volume = 0.85f)
    {
        SireneAktif = aktif;
        if (sumberSirene == null) return;
        sumberSirene.volume = volume;
        if (aktif && !sumberSirene.isPlaying) sumberSirene.Play();
        if (!aktif) sumberSirene.Stop();
    }
}
