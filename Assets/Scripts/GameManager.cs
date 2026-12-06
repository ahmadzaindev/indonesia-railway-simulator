// GameManager.cs — Menghubungkan tombol HUD, urutan otomatis kereta datang, dan teks status.
using UnityEngine;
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
        if (panelJeda) panelJeda.SetActive(true);
    }

    public void Lanjut()
    {
        Klik();
        Time.timeScale = 1f;
        if (panelJeda) panelJeda.SetActive(false);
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
