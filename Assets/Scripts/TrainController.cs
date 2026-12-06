// TrainController.cs — Kereta sederhana Tahap 1: lokomotif gaya CC201 + gerbong penumpang
// melintas berkala, klakson sebelum perlintasan, deru roda mengikuti jarak.
using System;
using UnityEngine;

public class TrainController : MonoBehaviour
{
    public float kecepatan = 15f;            // m/detik (~54 km/jam)
    public float jarakMulai = 190f;          // posisi awal dari perlintasan
    public float jedaAntarKereta = 26f;      // detik menunggu sebelum lintasan berikutnya
    public float jarakPeringatan = 120f;     // mulai urutan peringatan
    public float jarakKlakson = 85f;
    public float panjangRangkaian = 105f;
    // Keselarasan rel (wajib lurus di jalan relnya): sumbu rel dunia & tinggi kepala rel.
    public float zRelTimur = 2.3f;       // rel utara: kereta arah timur (+X)
    public float zRelBarat = -2.3f;      // rel selatan: kereta arah barat (-X)
    public float tinggiKepalaRel = 0.44f;
    public float radiusRoda = 0.42f;
    public float setengahLebarRel = 0.5335f; // jarak pusat rel dari sumbu jalur (gauge 1067 mm)
    public Transform[] roda;
    public AudioSource sumberKlakson;
    public AudioSource sumberDeru;
    public Transform pemain;

    public event Action SaatMendekat;
    public event Action SaatLewat;
    public bool SedangMelintas { get; private set; }
    public bool DalamZonaPeringatan { get; private set; }

    float posisi;          // koordinat sepanjang rel (x lokal dunia)
    float arah = 1f;       // +1 ke timur, -1 ke barat
    float timerJeda;
    bool sudahKlakson;
    bool sudahPeringatan;
    bool bergerak;
    float rotasiRoda;

    void Start()
    {
        if (sumberKlakson != null) sumberKlakson.clip = AudioSynth.Klakson();
        if (sumberDeru != null) { sumberDeru.clip = AudioSynth.DeruKereta(); sumberDeru.loop = true; }
        SiapkanLintasanBerikutnya(awal: true);
    }

    void SiapkanLintasanBerikutnya(bool awal = false)
    {
        arah = -arah;
        posisi = -arah * jarakMulai;
        bergerak = false;
        timerJeda = awal ? 6f : jedaAntarKereta;
        sudahKlakson = false;
        sudahPeringatan = false;
        SedangMelintas = false;
        DalamZonaPeringatan = false;
        TerapkanPosisi();
        if (sumberDeru != null) sumberDeru.Stop();
    }

    void Update()
    {
        if (!bergerak)
        {
            timerJeda -= Time.deltaTime;
            if (timerJeda <= 0f)
            {
                bergerak = true;
                if (sumberDeru != null) sumberDeru.Play();
            }
            return;
        }

        posisi += arah * kecepatan * Time.deltaTime;
        TerapkanPosisi();

        // roda berputar
        rotasiRoda += arah * kecepatan / 0.42f * Mathf.Rad2Deg * Time.deltaTime;
        if (roda != null)
            foreach (var r in roda)
                if (r != null) r.localRotation = Quaternion.Euler(0f, 0f, -rotasiRoda);

        float jarakKePerlintasan = Mathf.Abs(posisi);
        float ekor = posisi - arah * panjangRangkaian;

        if (!sudahPeringatan && jarakKePerlintasan <= jarakPeringatan)
        {
            sudahPeringatan = true;
            DalamZonaPeringatan = true;
            SaatMendekat?.Invoke();
        }
        if (!sudahKlakson && jarakKePerlintasan <= jarakKlakson)
        {
            sudahKlakson = true;
            if (sumberKlakson != null) sumberKlakson.Play();
        }

        SedangMelintas = (arah > 0 ? (posisi > -8f && ekor < 8f) : (posisi < 8f && ekor > -8f));

        // volume deru mengikuti jarak ke pemain
        if (sumberDeru != null && pemain != null)
        {
            float d = Vector3.Distance(transform.position, pemain.position);
            sumberDeru.volume = Mathf.Clamp01(1.15f - d / 140f) * 0.85f;
        }

        bool selesai = arah > 0 ? ekor > jarakMulai * 0.55f : ekor < -jarakMulai * 0.55f;
        if (selesai)
        {
            DalamZonaPeringatan = false;
            SedangMelintas = false;
            SaatLewat?.Invoke();
            SiapkanLintasanBerikutnya();
        }
    }

    void TerapkanPosisi()
    {
        // Model kereta dibangun memanjang di sumbu lokal +X (depan +X), lebar di sumbu lokal Z.
        // Agar lurus tepat di atas rel: yaw 0 (arah timur) / 180 (arah barat), Z root persis sumbu rel,
        // Y root 0 sehingga roda (pusat Y = tinggiKepalaRel + radiusRoda) menyentuh kepala rel.
        float zRel = arah > 0 ? zRelTimur : zRelBarat;
        transform.position = new Vector3(posisi, 0f, zRel);
        transform.rotation = Quaternion.Euler(0f, arah > 0 ? 0f : 180f, 0f);
    }

    // Untuk render-check editor: letakkan kereta di depan perlintasan (arah barat, rel selatan).
    public void PosisikanUntukFoto(float x)
    {
        posisi = x;
        arah = -1f;
        TerapkanPosisi();
    }

    // Audit keselarasan: setiap poros roda harus tepat di atas kepala rel (Z & Y), tanpa offset lateral.
    public string AuditRel()
    {
        float zRel = arah > 0 ? zRelTimur : zRelBarat;
        float maksDevZ = 0f, maksDevY = 0f;
        int jumlah = 0;
        if (roda != null)
        {
            foreach (var r in roda)
            {
                if (r == null) continue;
                Vector3 w = r.position;
                float devZ = Mathf.Abs(Mathf.Abs(w.z - zRel) - setengahLebarRel);
                float devY = Mathf.Abs((w.y - radiusRoda) - tinggiKepalaRel);
                maksDevZ = Mathf.Max(maksDevZ, devZ);
                maksDevY = Mathf.Max(maksDevY, devY);
                jumlah++;
            }
        }
        string hasil = $"[AuditRel] poros={jumlah} zRel={zRel:F3} rootZ={transform.position.z:F3} " +
                       $"yaw={transform.eulerAngles.y:F1} devZmaks={maksDevZ:F4}m devYmaks={maksDevY:F4}m";
        Debug.Log(hasil);
        return hasil;
    }
}
