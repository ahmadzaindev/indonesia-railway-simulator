// CrossingController.cs — Palang pintu (2 sisi), lampu peringatan merah berkedip, bel, sirene.
using UnityEngine;

public class CrossingController : MonoBehaviour
{
    [Header("Palang")]
    public Transform[] porosPalang;          // pivot lengan palang
    public float sudutTurun = 0f;            // horizontal (menutup)
    public float sudutNaik = -82f;           // tegak (terbuka)
    public float kecepatanPalang = 38f;      // derajat/detik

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

        // kedip lampu bergantian
        if (PeringatanAktif)
        {
            timerKedip += Time.deltaTime;
            if (timerKedip >= periodeKedip)
            {
                timerKedip = 0f;
                faseKedip = !faseKedip;
                AturLampu(faseKedip, !faseKedip);
            }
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
        PeringatanAktif = aktif;
        timerKedip = 0f;
        faseKedip = true;
        if (aktif)
        {
            AturLampu(true, false);
            if (sumberBel != null && !sumberBel.isPlaying) sumberBel.Play();
        }
        else
        {
            AturLampu(false, false);
            if (sumberBel != null) sumberBel.Stop();
        }
    }

    public void AturSirene(bool aktif)
    {
        SireneAktif = aktif;
        if (sumberSirene == null) return;
        if (aktif && !sumberSirene.isPlaying) sumberSirene.Play();
        if (!aktif) sumberSirene.Stop();
    }
}
