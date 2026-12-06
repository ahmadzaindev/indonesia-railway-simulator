// JadwalKereta122.cs — Jadwal kereta 1.2.2: kereta melintas perlintasan tiap 5 menit (300 dtk),
// rotasi CC201 → KRL → Babaranjang → KRL, arah bergantian di jalur tunggal.
// Peringatan dini tepat 5 menit sebelum tiba (notifikasi + tanda berkedip pelan),
// tanda berkedip cepat + bel pada 20 detik terakhir. Stasiun tetap sibuk ±25 gerakan/jam
// (masuk, berangkat, melintas, langsir loko cadangan antar jalur emplasemen 9 jalur).
// Kereta penumpang berhenti ±10 dtk di peron; Babaranjang melintas jalur barang tanpa berhenti.
using System;
using System.Collections.Generic;
using UnityEngine;

public class JalurPath
{
    public readonly List<Vector3> titik = new List<Vector3>();
    public readonly List<float> kumulatif = new List<float>();
    public float Panjang { get; private set; }

    public JalurPath(float zTujuan)
    {
        const float xAwal = -218f, xAkhir = 218f, langkah = 3f;
        float total = 0f;
        Vector3 sebelumnya = Vector3.zero;
        bool pertama = true;
        for (float x = xAwal; x <= xAkhir; x += langkah)
        {
            var p = new Vector3(x, 0f, ProfilZ(x, zTujuan));
            if (!pertama) total += Vector3.Distance(sebelumnya, p);
            titik.Add(p);
            kumulatif.Add(total);
            sebelumnya = p;
            pertama = false;
        }
        Panjang = total;
    }

    // Profil wesel: jalur utama z=0 sampai x=98, kurva halus 98..134, lalu z jalur tujuan.
    public static float ProfilZ(float x, float zTujuan)
    {
        if (x <= 98f) return 0f;
        if (x >= 134f) return zTujuan;
        float t = (x - 98f) / 36f;
        float s = t * t * (3f - 2f * t);
        return zTujuan * s;
    }

    public static bool DiKurva(float x) => x > 98f && x < 134f;

    int Indeks(float s)
    {
        s = Mathf.Clamp(s, 0f, Panjang);
        int lo = 0, hi = kumulatif.Count - 1;
        while (lo < hi)
        {
            int mid = (lo + hi) / 2;
            if (kumulatif[mid] < s) lo = mid + 1; else hi = mid;
        }
        return Mathf.Max(1, lo);
    }

    public Vector3 TitikDi(float s)
    {
        int i = Indeks(s);
        float s0 = kumulatif[i - 1], s1 = kumulatif[i];
        float t = s1 > s0 ? (Mathf.Clamp(s, 0f, Panjang) - s0) / (s1 - s0) : 0f;
        return Vector3.Lerp(titik[i - 1], titik[i], t);
    }

    public Vector3 ArahDi(float s)
    {
        int i = Indeks(s);
        return (titik[i] - titik[i - 1]).normalized;
    }

    public float SUntukX(float x)
    {
        // titik terurut menurut x menaik
        for (int i = 1; i < titik.Count; i++)
        {
            if (titik[i].x >= x)
            {
                float t = Mathf.InverseLerp(titik[i - 1].x, titik[i].x, x);
                return Mathf.Lerp(kumulatif[i - 1], kumulatif[i], t);
            }
        }
        return Panjang;
    }
}

public class RangkaianKereta
{
    public string Jenis = "";
    public GameObject Akar;
    public readonly List<Transform> Gerbong = new List<Transform>();
    public readonly List<float> OffsetPusat = new List<float>();   // jarak pusat gerbong dari ujung depan
    public readonly List<Transform> Roda = new List<Transform>();
    public readonly List<float> OffsetRoda = new List<float>();    // jarak poros roda dari ujung depan
    public float Panjang;
    public float KecepatanJelajah = 15f;
    public float Akselerasi = 0.55f;
    public float Deselerasi = 0.85f;
    public bool BerhentiStasiun;
    public AudioSource SumberMesin;
    public AudioSource SumberKlakson;
    public AudioSource SumberDeru;
    public Light LampuSorot;
    public bool Aktif;

    public void TerapkanPosisi(JalurPath jalur, float sDepan, int arah)
    {
        for (int i = 0; i < Gerbong.Count; i++)
        {
            float s = sDepan - arah * OffsetPusat[i];
            Vector3 pos = jalur.TitikDi(s);
            Vector3 arahV = jalur.ArahDi(s) * arah;
            float yaw = Mathf.Atan2(arahV.x, arahV.z) * Mathf.Rad2Deg - 90f;
            Gerbong[i].position = pos;
            Gerbong[i].rotation = Quaternion.Euler(0f, yaw, 0f);
        }
    }

    float rotasiRoda;
    public void PutarRoda(float kecepatan, int arah, float dt)
    {
        rotasiRoda += arah * kecepatan / 0.42f * Mathf.Rad2Deg * dt;
        foreach (var r in Roda)
            if (r != null) r.localRotation = Quaternion.Euler(0f, 0f, -rotasiRoda);
    }

    // Audit rel: hanya poros di segmen lurus (jalur utama & jalur stasiun lurus).
    public string AuditRel(JalurPath jalur, float sDepan, int arah)
    {
        float maksDevZ = 0f, maksDevY = 0f;
        int jumlah = 0;
        for (int i = 0; i < Roda.Count; i++)
        {
            if (Roda[i] == null) continue;
            float s = sDepan - arah * OffsetRoda[i];
            Vector3 p = jalur.TitikDi(s);
            if (JalurPath.DiKurva(p.x)) continue; // audit di segmen lurus saja
            Vector3 w = Roda[i].position;
            float devZ = Mathf.Abs(Mathf.Abs(w.z - p.z) - 0.5335f);
            float devY = Mathf.Abs((w.y - 0.42f) - 0.44f);
            maksDevZ = Mathf.Max(maksDevZ, devZ);
            maksDevY = Mathf.Max(maksDevY, devY);
            jumlah++;
        }
        string hasil = $"[AuditRel122] {Jenis} porosLurus={jumlah} devZmaks={maksDevZ:F4}m devYmaks={maksDevY:F4}m";
        Debug.Log(hasil);
        return hasil;
    }
}

public class JadwalKereta122 : MonoBehaviour
{
    public const float IntervalJadwal = 300f;      // kereta melintas perlintasan tiap 5 menit
    public const float WaktuTibaPertama = 30f;     // kereta pertama tiba di perlintasan ±30 dtk
    public const float JendelaPeringatanDini = 300f; // notifikasi + tanda berkedip pelan 5 menit sebelum tiba
    public const float JendelaPeringatan = 20f;    // tanda berkedip cepat + bel ±20 dtk sebelum melintas
    public const float LamaBerhenti = 10f;         // berhenti di stasiun ±10 dtk
    public static readonly string[] RotasiJenis = { "CC201", "KRL", "Babaranjang", "KRL" };

    public static float ZJalur(int jalur1Sampai9) => (jalur1Sampai9 - 5) * 6.4f;
    public const float XPusatPeron = 162f;

    public event Action<string, int> SaatMasukStasiun;      // jenis, jalur
    public event Action<string> SaatBerangkatStasiun;       // jenis
    public event Action<string> SaatMelintasPerlintasan;   // jenis
    public event Action<bool> SaatPeringatanBerubah;        // tanda KERETA DATANG aktif (20 dtk)?
    public event Action SaatPeringatanDini;                 // tepat 5 menit sebelum kereta tiba
    public event Action<string> SaatBerhentiDarurat;        // jenis
    public event Action<string> SaatGerakanStasiun;         // teks gerakan (langsir dll.)

    public string JenisBerikutnya { get; private set; } = "CC201";
    public float HitungMundur { get; private set; } = WaktuTibaPertama;
    public bool PeringatanAktif { get; private set; }
    public bool PeringatanDiniAktif { get; private set; }
    public int GerakanJamIni => gerakanStasiun.Count;
    public bool KeretaDiPerlintasan { get; private set; }
    public bool AdaKeretaAktif => aktif != null;
    public string JenisAktif => aktif?.Jenis ?? "";
    public int JalurAktif { get; private set; }
    public bool BerhentiDaruratAktif { get; private set; }
    public bool KeretaSedangBerhentiStasiun => aktif != null && fase == Fase.Berhenti;
    public float KecepatanAktif => aktif != null ? kecepatan : 0f;
    public float PosisiDepanX => aktif != null ? jalurAktif.TitikDi(sDepan).x : 999f;

    enum Fase { Masuk, Berhenti, Berangkat, Keluar }
    Fase fase;
    RangkaianKereta aktif;
    JalurPath jalurAktif;
    float sDepan;
    float kecepatan;
    int arahAktif = -1;
    float sPerlintasan;
    float sBerhenti;
    bool sudahBerhenti;
    bool daruratSudahLapor;
    bool sudahKlakson;
    bool sudahMelintas;
    float timerBerhenti;
    float waktuSlotBerikutnya = WaktuTibaPertama;
    int indeksSlot;
    float timerEta;
    float etaTersimpan = WaktuTibaPertama;
    bool diniSudahMenyala = true; // slot pertama (30 dtk) tanpa notifikasi 5 menit
    readonly List<float> gerakanStasiun = new List<float>();

    // Loko langsir (CC205 cadangan) bergerak antar jalur emplasemen.
    RangkaianKereta lokoLangsir;
    float xLangsir = 185f;
    int jalurLangsir = 9;
    int jalurTujuanLangsir = 9;
    int faseLangsir; // 0 diam, 1 ke barat (wesel), 2 ke timur (jalur tujuan)
    float timerLangsir = 90f;

    readonly Dictionary<string, RangkaianKereta> rangkaian = new Dictionary<string, RangkaianKereta>();
    readonly Dictionary<float, JalurPath> cacheJalur = new Dictionary<float, JalurPath>();
    Transform pemain;
    AudioSource belBerangkat;

    JalurPath JalurUntuk(float z)
    {
        if (!cacheJalur.TryGetValue(z, out var j)) { j = new JalurPath(z); cacheJalur[z] = j; }
        return j;
    }

    public void Inisialisasi(Transform pemainTransform)
    {
        pemain = pemainTransform;
        var cc201 = BangunKereta122.BangunCC201DariScene();
        if (cc201 != null) rangkaian["CC201"] = cc201;
        rangkaian["Babaranjang"] = BangunKereta122.BangunBabaranjang();
        rangkaian["KRL"] = BangunKereta122.BangunKRL("KRL Commuter Line");
        foreach (var r in rangkaian.Values)
        {
            r.Akar.SetActive(false);
            r.Aktif = false;
        }
        BangunKereta122.BangunKeretaParkir();
        lokoLangsir = BangunKereta122.LokoLangsir;

        var belGo = new GameObject("BelBerangkatStasiun");
        belGo.transform.position = new Vector3(XPusatPeron, 4f, -8f);
        belBerangkat = belGo.AddComponent<AudioSource>();
        belBerangkat.clip = AudioSynth.BelBerangkat();
        belBerangkat.spatialBlend = 0.5f;
        belBerangkat.volume = 0.8f;

        JenisBerikutnya = RotasiJenis[0];
        HitungMundur = WaktuTibaPertama;
    }

    int ArahSlot(int slot) => slot % 2 == 0 ? -1 : 1; // slot genap: dari timur (ke barat)

    int PilihJalur(string jenis)
    {
        if (jenis == "Babaranjang") return 1; // jalur barang
        foreach (int j in new[] { 4, 6, 3, 8, 5, 9 })
            if (!BangunKereta122.JalurTerisiParkir(j)) return j;
        return 5;
    }

    void CatatGerakan()
    {
        gerakanStasiun.Add(Time.time);
        while (gerakanStasiun.Count > 0 && gerakanStasiun[0] < Time.time - 3600f)
            gerakanStasiun.RemoveAt(0);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        LangkahLangsir(dt);
        if (aktif == null)
        {
            CobaSpawn();
            timerEta -= dt;
            if (timerEta <= 0f)
            {
                timerEta = 0.5f;
                HitungMundur = Mathf.Max(0f, waktuSlotBerikutnya - Time.time);
            }
            PerbaruiPeringatanDini(HitungMundur);
            return;
        }
        LangkahAktif(dt);
        timerEta -= dt;
        if (timerEta <= 0f)
        {
            timerEta = 0.5f;
            etaTersimpan = HitungEta();
        }
        HitungMundur = etaTersimpan;
        PerbaruiPeringatanDini(etaTersimpan);
        bool peringatan = etaTersimpan <= JendelaPeringatan || KeretaDiPerlintasan;
        if (peringatan != PeringatanAktif)
        {
            PeringatanAktif = peringatan;
            SaatPeringatanBerubah?.Invoke(peringatan);
        }
    }

    void PerbaruiPeringatanDini(float eta)
    {
        PeringatanDiniAktif = eta <= JendelaPeringatanDini;
        if (!diniSudahMenyala && eta <= JendelaPeringatanDini && eta >= 60f)
        {
            diniSudahMenyala = true;
            SaatPeringatanDini?.Invoke();
        }
    }

    void LangkahLangsir(float dt)
    {
        if (lokoLangsir == null || lokoLangsir.Gerbong.Count == 0) return;
        var loko = lokoLangsir.Gerbong[0];
        if (faseLangsir == 0)
        {
            timerLangsir -= dt;
            bool weselBebas = aktif == null || PosisiDepanX < 100f;
            if (timerLangsir <= 0f && weselBebas)
            {
                var pilihan = new List<int> { 3, 4, 5, 6, 8, 9 };
                pilihan.Remove(jalurLangsir);
                if (aktif != null) pilihan.Remove(JalurAktif);
                if (pilihan.Count > 0)
                {
                    jalurTujuanLangsir = pilihan[UnityEngine.Random.Range(0, pilihan.Count)];
                    faseLangsir = 1;
                }
                timerLangsir = UnityEngine.Random.Range(300f, 420f);
            }
            return;
        }
        const float kecepatanLangsir = 4.5f;
        if (faseLangsir == 1)
        {
            xLangsir -= kecepatanLangsir * dt;
            if (xLangsir <= 118f) { xLangsir = 118f; faseLangsir = 2; }
            TerapkanLangsir(ZJalur(jalurLangsir));
        }
        else
        {
            xLangsir += kecepatanLangsir * dt;
            if (xLangsir >= 185f)
            {
                xLangsir = 185f;
                faseLangsir = 0;
                jalurLangsir = jalurTujuanLangsir;
                CatatGerakan();
                SaatGerakanStasiun?.Invoke($"Loko langsir pindah ke Jalur {jalurLangsir}");
            }
            TerapkanLangsir(ZJalur(jalurTujuanLangsir));
        }
    }

    void TerapkanLangsir(float zTujuan)
    {
        var loko = lokoLangsir.Gerbong[0];
        float z = JalurPath.ProfilZ(xLangsir, zTujuan);
        float zDepan = JalurPath.ProfilZ(xLangsir + 2f, zTujuan);
        float yaw = Mathf.Atan2(2f, zDepan - z) * Mathf.Rad2Deg - 90f;
        loko.position = new Vector3(xLangsir, 0f, z);
        loko.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    void CobaSpawn()
    {
        string jenis = RotasiJenis[indeksSlot % RotasiJenis.Length];
        if (!rangkaian.ContainsKey(jenis)) return;
        JenisBerikutnya = jenis;
        int arah = ArahSlot(indeksSlot);
        int jalur = PilihJalur(jenis);
        var r = rangkaian[jenis];
        var jalurPath = JalurUntuk(ZJalur(jalur));
        float waktuTempuh = SimulasiWaktuTempuh(r, jalurPath, arah);
        if (Time.time < waktuSlotBerikutnya - waktuTempuh) return;
        Spawn(r, jalurPath, arah, jalur);
    }

    void Spawn(RangkaianKereta r, JalurPath jalurPath, int arah, int jalur)
    {
        aktif = r;
        jalurAktif = jalurPath;
        arahAktif = arah;
        JalurAktif = jalur;
        sPerlintasan = jalurPath.SUntukX(0f);
        sDepan = arah > 0 ? 2f : jalurPath.Panjang - 2f;
        kecepatan = r.KecepatanJelajah;
        fase = Fase.Masuk;
        sudahBerhenti = false;
        sudahKlakson = false;
        sudahMelintas = false;
        timerBerhenti = 0f;
        sBerhenti = jalurPath.SUntukX(XPusatPeron + arah * r.Panjang / 2f);
        r.Akar.SetActive(true);
        r.Aktif = true;
        r.TerapkanPosisi(jalurPath, sDepan, arah);
        if (r.SumberMesin != null) r.SumberMesin.Play();
        if (r.SumberDeru != null) r.SumberDeru.Play();
        etaTersimpan = HitungEta();
    }

    float SimulasiWaktuTempuh(RangkaianKereta r, JalurPath jalurPath, int arah)
    {
        float sP = jalurPath.SUntukX(0f);
        float s = arah > 0 ? 2f : jalurPath.Panjang - 2f;
        float v = r.KecepatanJelajah;
        float sStop = jalurPath.SUntukX(XPusatPeron + arah * r.Panjang / 2f);
        bool berhenti = false;
        float dwell = 0f;
        float t = 0f;
        const float dt = 0.2f;
        for (int i = 0; i < 4000; i++)
        {
            float distCross = (sP - s) * arah;
            if (distCross <= 0f) break;
            float vTarget = r.KecepatanJelajah;
            float x = jalurPath.TitikDi(s).x;
            if (JalurPath.DiKurva(x)) vTarget = Mathf.Min(vTarget, 7f);
            if (r.BerhentiStasiun && !berhenti)
            {
                float distStop = (sStop - s) * arah;
                if (distStop > 0f)
                    vTarget = Mathf.Min(vTarget, Mathf.Sqrt(2f * r.Deselerasi * Mathf.Max(0f, distStop - 0.2f)));
                else if (v <= 0.05f)
                {
                    dwell += dt;
                    if (dwell >= LamaBerhenti) berhenti = true;
                    vTarget = 0f;
                }
            }
            v = v < vTarget ? Mathf.Min(vTarget, v + r.Akselerasi * dt) : Mathf.Max(vTarget, v - r.Deselerasi * dt);
            s += arah * v * dt;
            t += dt;
        }
        return t;
    }

    float HitungEta()
    {
        if (aktif == null) return Mathf.Max(0f, waktuSlotBerikutnya - Time.time);
        float s = sDepan;
        float v = kecepatan;
        bool berhenti = sudahBerhenti;
        float dwell = fase == Fase.Berhenti ? LamaBerhenti - timerBerhenti : 0f;
        float t = 0f;
        const float dt = 0.2f;
        for (int i = 0; i < 4000; i++)
        {
            float distCross = (sPerlintasan - s) * arahAktif;
            if (distCross <= 0f) return 0f;
            if (dwell > 0f) { dwell -= dt; t += dt; continue; }
            float vTarget = aktif.KecepatanJelajah;
            float x = jalurAktif.TitikDi(s).x;
            if (JalurPath.DiKurva(x)) vTarget = Mathf.Min(vTarget, 7f);
            if (BerhentiDaruratAktif)
            {
                float distStop = distCross - 22f;
                if (distStop > 0f) vTarget = Mathf.Min(vTarget, Mathf.Sqrt(2f * aktif.Deselerasi * distStop));
                else vTarget = 0f;
            }
            else if (aktif.BerhentiStasiun && !berhenti)
            {
                float distStop = (sBerhenti - s) * arahAktif;
                if (distStop > 0f)
                    vTarget = Mathf.Min(vTarget, Mathf.Sqrt(2f * aktif.Deselerasi * Mathf.Max(0f, distStop - 0.2f)));
                else if (v <= 0.05f) { dwell = LamaBerhenti; berhenti = true; vTarget = 0f; }
            }
            v = v < vTarget ? Mathf.Min(vTarget, v + aktif.Akselerasi * dt) : Mathf.Max(vTarget, v - aktif.Deselerasi * dt);
            s += arahAktif * v * dt;
            t += dt;
        }
        return t;
    }

    void LangkahAktif(float dt)
    {
        var r = aktif;
        float distCross = (sPerlintasan - sDepan) * arahAktif;
        float distEkor = distCross + r.Panjang;
        KeretaDiPerlintasan = distCross <= 6f && distEkor >= -6f;

        if (!sudahKlakson && distCross <= 190f && distCross > 0f)
        {
            sudahKlakson = true;
            if (r.SumberKlakson != null) r.SumberKlakson.Play();
        }
        if (!sudahMelintas && distCross <= 0f)
        {
            sudahMelintas = true;
            CatatGerakan();
            SaatMelintasPerlintasan?.Invoke(r.Jenis);
        }

        if (fase == Fase.Berhenti)
        {
            timerBerhenti += dt;
            if (timerBerhenti >= LamaBerhenti && !BerhentiDaruratAktif)
            {
                fase = Fase.Berangkat;
                sudahBerhenti = true;
                if (belBerangkat != null) belBerangkat.Play();
                CatatGerakan();
                SaatBerangkatStasiun?.Invoke(r.Jenis);
            }
            TerapkanGerak(0f, dt);
            return;
        }

        float vTarget = r.KecepatanJelajah;
        float xDepan = jalurAktif.TitikDi(sDepan).x;
        if (JalurPath.DiKurva(xDepan)) vTarget = Mathf.Min(vTarget, 7f);

        bool daruratBerlaku = BerhentiDaruratAktif && distCross > 0f;
        if (daruratBerlaku)
        {
            float distStop = distCross - 22f;
            vTarget = distStop > 0f
                ? Mathf.Min(vTarget, Mathf.Sqrt(2f * r.Deselerasi * distStop))
                : 0f;
            if (kecepatan <= 0.05f && distStop <= 1.5f && fase != Fase.Berhenti && !daruratSudahLapor)
            {
                daruratSudahLapor = true;
                SaatBerhentiDarurat?.Invoke(r.Jenis);
            }
        }
        else if (r.BerhentiStasiun && !sudahBerhenti && fase == Fase.Masuk)
        {
            float distStop = (sBerhenti - sDepan) * arahAktif;
            if (distStop > 0f)
                vTarget = Mathf.Min(vTarget, Mathf.Sqrt(2f * r.Deselerasi * Mathf.Max(0f, distStop - 0.2f)));
            if (distStop <= 0.6f && kecepatan <= 0.4f)
            {
                fase = Fase.Berhenti;
                timerBerhenti = 0f;
                kecepatan = 0f;
                sDepan = sBerhenti;
                CatatGerakan();
                SaatMasukStasiun?.Invoke(r.Jenis, JalurAktif);
                TerapkanGerak(0f, dt);
                return;
            }
        }

        kecepatan = kecepatan < vTarget
            ? Mathf.Min(vTarget, kecepatan + r.Akselerasi * dt)
            : Mathf.Max(vTarget, kecepatan - r.Deselerasi * dt);
        TerapkanGerak(kecepatan, dt);

        // selesai: ekor melewati ujung jalur
        float sEkor = sDepan - arahAktif * r.Panjang;
        bool keluar = arahAktif > 0 ? sEkor > jalurAktif.Panjang - 4f : sEkor < 4f;
        if (keluar) SelesaiAktif();
    }

    void TerapkanGerak(float v, float dt)
    {
        sDepan += arahAktif * v * dt;
        sDepan = Mathf.Clamp(sDepan, 0f, jalurAktif.Panjang);
        aktif.TerapkanPosisi(jalurAktif, sDepan, arahAktif);
        aktif.PutarRoda(v, arahAktif, dt);
        AturSuaraAktif(v);
    }

    void AturSuaraAktif(float v)
    {
        if (aktif == null || pemain == null) return;
        Vector3 posDepan = jalurAktif.TitikDi(sDepan);
        float d = Vector3.Distance(posDepan, pemain.position);
        float faktor = Mathf.Clamp01(1.2f - d / 170f);
        if (aktif.SumberMesin != null)
            aktif.SumberMesin.volume = faktor * (0.25f + 0.55f * Mathf.Clamp01(v / aktif.KecepatanJelajah));
        if (aktif.SumberDeru != null)
            aktif.SumberDeru.volume = faktor * 0.7f * Mathf.Clamp01(v / aktif.KecepatanJelajah);
        if (aktif.LampuSorot != null)
            aktif.LampuSorot.intensity = WaktuHariManager.MalamAktif ? 4.2f : WaktuHariManager.SenjaAktif ? 2.4f : 0.7f;
    }

    void SelesaiAktif()
    {
        if (aktif.SumberMesin != null) aktif.SumberMesin.Stop();
        if (aktif.SumberDeru != null) aktif.SumberDeru.Stop();
        aktif.Akar.SetActive(false);
        aktif.Aktif = false;
        aktif = null;
        KeretaDiPerlintasan = false;
        indeksSlot++;
        diniSudahMenyala = false;
        waktuSlotBerikutnya += IntervalJadwal;
        if (waktuSlotBerikutnya < Time.time + 20f) waktuSlotBerikutnya = Time.time + 20f;
        JenisBerikutnya = RotasiJenis[indeksSlot % RotasiJenis.Length];
        etaTersimpan = Mathf.Max(0f, waktuSlotBerikutnya - Time.time);
        if (PeringatanAktif)
        {
            PeringatanAktif = false;
            SaatPeringatanBerubah?.Invoke(false);
        }
    }

    public void AturBerhentiDarurat(bool aktifDarurat)
    {
        BerhentiDaruratAktif = aktifDarurat;
        if (!aktifDarurat) daruratSudahLapor = false;
        etaTersimpan = HitungEta();
    }

    // ---------- API untuk uji ----------
    public string AuditRelAktif()
    {
        if (aktif == null) return "[AuditRel122] tidak ada kereta aktif";
        return aktif.AuditRel(jalurAktif, sDepan, arahAktif);
    }

    public string AuditRelSemua()
    {
        var hasil = new System.Text.StringBuilder();
        foreach (var kv in rangkaian)
        {
            var j = JalurUntuk(ZJalur(PilihJalur(kv.Key)));
            float s = j.SUntukX(160f);
            kv.Value.TerapkanPosisi(j, s, -1);
            hasil.AppendLine(kv.Value.AuditRel(j, s, -1));
        }
        if (aktif != null) aktif.TerapkanPosisi(jalurAktif, sDepan, arahAktif);
        return hasil.ToString();
    }

    public void PaksaSpawnBerikutnya()
    {
        if (aktif != null) return;
        waktuSlotBerikutnya = Time.time;
        CobaSpawn();
    }

    public void PaksaAman()
    {
        // untuk uji: selesaikan kereta aktif & mundurkan slot berikutnya jauh (perlintasan aman)
        if (aktif != null) SelesaiAktif();
        waktuSlotBerikutnya = Time.time + 240f;
        etaTersimpan = 240f;
        HitungMundur = etaTersimpan;
        if (PeringatanAktif)
        {
            PeringatanAktif = false;
            SaatPeringatanBerubah?.Invoke(false);
        }
        KeretaDiPerlintasan = false;
    }

    public void PaksaEtaPeringatan()
    {
        // majukan kereta aktif ke jendela peringatan (untuk uji)
        if (aktif == null) PaksaSpawnBerikutnya();
        if (aktif == null) return;
        sDepan = sPerlintasan - arahAktif * 120f;
        sudahBerhenti = true;
        fase = Fase.Berangkat;
        kecepatan = aktif.KecepatanJelajah;
        aktif.TerapkanPosisi(jalurAktif, sDepan, arahAktif);
        etaTersimpan = HitungEta();
    }
}
