// Kendaraan122.cs — Kendaraan jalan raya 1.2.2: mobil, motor, truk prosedural di jalan
// perlintasan. Berhenti antre di belakang palang, berhenti untuk kereta walau palang terbuka,
// berhenti untuk pemain di depan, jaga jarak antre. Kinetik, maks ±6 aktif.
using System.Collections.Generic;
using UnityEngine;

public class Kendaraan122 : MonoBehaviour
{
    class Kendaraan
    {
        public Transform Akar;
        public int Arah;              // +1 bergerak ke +Z, -1 ke -Z
        public float Panjang;
        public float KecepatanTarget;
        public float Kecepatan;
        public readonly List<Transform> Roda = new List<Transform>();
        public Light Sorot;
        public Renderer[] LampuDepan;
        public float rotasiRoda;
    }

    readonly List<Kendaraan> aktif = new List<Kendaraan>();
    readonly Dictionary<string, Material> bahan = new Dictionary<string, Material>();
    CrossingController perlintasan;
    JadwalKereta122 jadwal;
    Transform pemain;
    float timerSpawn = 3f;
    public bool HujanAktif;
    public int JumlahAktif => aktif.Count;
    public bool AdaKendaraanDiPerlintasan
    {
        get
        {
            foreach (var k in aktif)
                if (Mathf.Abs(k.Akar.position.z) < 9f) return true;
            return false;
        }
    }

    const float GarisBerhenti = 7.6f;
    const int MaksAktif = 6;

    public void Inisialisasi(CrossingController perlintasanRef, JadwalKereta122 jadwalRef, Transform pemainRef)
    {
        perlintasan = perlintasanRef;
        jadwal = jadwalRef;
        pemain = pemainRef;
    }

    Material Mat(string nama, Color warna, float metalik = 0f, float halus = 0.4f, float emisi = 0f)
    {
        if (bahan.TryGetValue(nama, out var m)) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.color = warna;
        m.SetFloat("_Metallic", metalik);
        m.SetFloat("_Smoothness", halus);
        if (emisi > 0f)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", warna * emisi);
        }
        bahan[nama] = m;
        return m;
    }

    GameObject Kotak(Transform induk, string nama, Vector3 pos, Vector3 ukuran, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nama;
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localScale = ukuran;
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        Object.Destroy(go.GetComponent<BoxCollider>());
        return go;
    }

    void RodaKendaraan(Kendaraan k, Transform induk, Vector3 pos, float radius)
    {
        var poros = new GameObject("RodaKendaraan");
        poros.transform.SetParent(induk, false);
        poros.transform.localPosition = pos;
        var roda = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        roda.name = "Ban";
        roda.transform.SetParent(poros.transform, false);
        roda.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        roda.transform.localScale = new Vector3(radius * 2f, 0.09f, radius * 2f);
        roda.GetComponent<MeshRenderer>().sharedMaterial = Mat("BanHitam", new Color(0.04f, 0.04f, 0.05f));
        Object.Destroy(roda.GetComponent<CapsuleCollider>());
        k.Roda.Add(poros.transform);
    }

    Kendaraan BuatMobil(int arah, Color warna)
    {
        var akar = new GameObject("Mobil");
        var k = new Kendaraan { Akar = akar.transform, Arah = arah, Panjang = 4.2f, KecepatanTarget = Random.Range(9f, 12f) };
        var t = akar.transform;
        var cat = Mat("Cat" + ColorUtility.ToHtmlStringRGB(warna), warna, 0.4f, 0.75f);
        var kaca = Mat("KacaMobil", new Color(0.07f, 0.11f, 0.16f), 0.6f, 0.85f);
        Kotak(t, "BodiBawah", new Vector3(0f, 0.55f, 0f), new Vector3(1.78f, 0.62f, 4.2f), cat);
        Kotak(t, "Kabin", new Vector3(0f, 1.08f, -0.15f), new Vector3(1.62f, 0.55f, 2.1f), cat);
        Kotak(t, "KacaDepan", new Vector3(0f, 1.1f, 0.92f), new Vector3(1.5f, 0.5f, 0.06f), kaca);
        Kotak(t, "KacaBelakang", new Vector3(0f, 1.1f, -1.22f), new Vector3(1.5f, 0.5f, 0.06f), kaca);
        Kotak(t, "KacaSamping", new Vector3(0.82f, 1.12f, -0.15f), new Vector3(0.03f, 0.42f, 1.9f), kaca);
        Kotak(t, "KacaSamping2", new Vector3(-0.82f, 1.12f, -0.15f), new Vector3(0.03f, 0.42f, 1.9f), kaca);
        Kotak(t, "BemparDepan", new Vector3(0f, 0.38f, 2.12f), new Vector3(1.8f, 0.25f, 0.12f), Mat("AbuGelapK", new Color(0.16f, 0.17f, 0.19f)));
        Kotak(t, "PlatNomor", new Vector3(0f, 0.55f, 2.19f), new Vector3(0.5f, 0.14f, 0.02f), Mat("PutihK", new Color(0.95f, 0.95f, 0.95f)));
        var lampuMat = Mat("LampuMobil", new Color(1f, 0.96f, 0.8f), 0f, 0.5f, 0f);
        var l1 = Kotak(t, "LampuDepanKiri", new Vector3(0.62f, 0.68f, 2.11f), new Vector3(0.36f, 0.16f, 0.04f), lampuMat);
        var l2 = Kotak(t, "LampuDepanKanan", new Vector3(-0.62f, 0.68f, 2.11f), new Vector3(0.36f, 0.16f, 0.04f), lampuMat);
        k.LampuDepan = new[] { l1.GetComponent<Renderer>(), l2.GetComponent<Renderer>() };
        Kotak(t, "LampuBelakang", new Vector3(0.62f, 0.68f, -2.11f), new Vector3(0.36f, 0.14f, 0.04f), Mat("LampuMerahK", new Color(0.7f, 0.08f, 0.1f), 0f, 0.4f, 0.6f));
        Kotak(t, "LampuBelakang2", new Vector3(-0.62f, 0.68f, -2.11f), new Vector3(0.36f, 0.14f, 0.04f), Mat("LampuMerahK", new Color(0.7f, 0.08f, 0.1f), 0f, 0.4f, 0.6f));
        RodaKendaraan(k, t, new Vector3(0.85f, 0.32f, 1.35f), 0.32f);
        RodaKendaraan(k, t, new Vector3(-0.85f, 0.32f, 1.35f), 0.32f);
        RodaKendaraan(k, t, new Vector3(0.85f, 0.32f, -1.35f), 0.32f);
        RodaKendaraan(k, t, new Vector3(-0.85f, 0.32f, -1.35f), 0.32f);
        PasangSorot(k, t, 2.15f, 0.7f);
        return k;
    }

    Kendaraan BuatMotor(int arah, Color warna)
    {
        var akar = new GameObject("Motor");
        var k = new Kendaraan { Akar = akar.transform, Arah = arah, Panjang = 2.0f, KecepatanTarget = Random.Range(8f, 11f) };
        var t = akar.transform;
        var cat = Mat("CatMotor" + ColorUtility.ToHtmlStringRGB(warna), warna, 0.3f, 0.6f);
        var hitam = Mat("BanHitam", new Color(0.04f, 0.04f, 0.05f));
        Kotak(t, "BodiMotor", new Vector3(0f, 0.55f, 0f), new Vector3(0.32f, 0.3f, 1.5f), cat);
        Kotak(t, "Jok", new Vector3(0f, 0.82f, -0.25f), new Vector3(0.3f, 0.1f, 0.7f), hitam);
        Kotak(t, "Setang", new Vector3(0f, 1.0f, 0.62f), new Vector3(0.55f, 0.06f, 0.06f), hitam);
        var lampu = Kotak(t, "LampuMotor", new Vector3(0f, 0.85f, 0.78f), new Vector3(0.18f, 0.14f, 0.05f), Mat("LampuMobil", new Color(1f, 0.96f, 0.8f)));
        k.LampuDepan = new[] { lampu.GetComponent<Renderer>() };
        // pengendara sederhana
        var kulit = Mat("KulitK", new Color(0.72f, 0.52f, 0.38f));
        Kotak(t, "BadanPengendara", new Vector3(0f, 1.15f, -0.2f), new Vector3(0.36f, 0.55f, 0.24f), Mat("BajuPengendara", new Color(0.2f, 0.35f, 0.6f)));
        var kepala = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        kepala.name = "KepalaPengendara";
        kepala.transform.SetParent(t, false);
        kepala.transform.localPosition = new Vector3(0f, 1.6f, -0.2f);
        kepala.transform.localScale = Vector3.one * 0.26f;
        kepala.GetComponent<MeshRenderer>().sharedMaterial = kulit;
        Object.Destroy(kepala.GetComponent<SphereCollider>());
        var helm = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        helm.name = "Helm";
        helm.transform.SetParent(t, false);
        helm.transform.localPosition = new Vector3(0f, 1.66f, -0.2f);
        helm.transform.localScale = new Vector3(0.3f, 0.22f, 0.3f);
        helm.GetComponent<MeshRenderer>().sharedMaterial = cat;
        Object.Destroy(helm.GetComponent<SphereCollider>());
        RodaKendaraan(k, t, new Vector3(0f, 0.3f, 0.75f), 0.3f);
        RodaKendaraan(k, t, new Vector3(0f, 0.3f, -0.7f), 0.3f);
        PasangSorot(k, t, 0.82f, 0.85f);
        return k;
    }

    Kendaraan BuatTruk(int arah, Color warna)
    {
        var akar = new GameObject("Truk");
        var k = new Kendaraan { Akar = akar.transform, Arah = arah, Panjang = 7.5f, KecepatanTarget = Random.Range(7f, 9.5f) };
        var t = akar.transform;
        var cat = Mat("CatTruk" + ColorUtility.ToHtmlStringRGB(warna), warna, 0.3f, 0.6f);
        var kaca = Mat("KacaMobil", new Color(0.07f, 0.11f, 0.16f), 0.6f, 0.85f);
        Kotak(t, "KabinTruk", new Vector3(0f, 1.35f, 2.6f), new Vector3(2.3f, 1.9f, 1.9f), cat);
        Kotak(t, "KacaTruk", new Vector3(0f, 1.8f, 3.56f), new Vector3(2.0f, 0.7f, 0.05f), kaca);
        Kotak(t, "BakTruk", new Vector3(0f, 1.5f, -1.0f), new Vector3(2.4f, 1.5f, 5.2f), Mat("BakKayu", new Color(0.45f, 0.32f, 0.2f)));
        Kotak(t, "MuatanTruk", new Vector3(0f, 2.35f, -1.0f), new Vector3(2.2f, 0.3f, 5.0f), Mat("TerpalTruk", new Color(0.2f, 0.35f, 0.25f)));
        Kotak(t, "Sasis", new Vector3(0f, 0.5f, 0f), new Vector3(2.0f, 0.3f, 7.4f), Mat("AbuGelapK", new Color(0.16f, 0.17f, 0.19f)));
        var l1 = Kotak(t, "LampuTruk", new Vector3(0.8f, 0.9f, 3.56f), new Vector3(0.34f, 0.18f, 0.04f), Mat("LampuMobil", new Color(1f, 0.96f, 0.8f)));
        var l2 = Kotak(t, "LampuTruk2", new Vector3(-0.8f, 0.9f, 3.56f), new Vector3(0.34f, 0.18f, 0.04f), Mat("LampuMobil", new Color(1f, 0.96f, 0.8f)));
        k.LampuDepan = new[] { l1.GetComponent<Renderer>(), l2.GetComponent<Renderer>() };
        RodaKendaraan(k, t, new Vector3(1.05f, 0.45f, 2.5f), 0.45f);
        RodaKendaraan(k, t, new Vector3(-1.05f, 0.45f, 2.5f), 0.45f);
        RodaKendaraan(k, t, new Vector3(1.05f, 0.45f, -2.2f), 0.45f);
        RodaKendaraan(k, t, new Vector3(-1.05f, 0.45f, -2.2f), 0.45f);
        RodaKendaraan(k, t, new Vector3(1.05f, 0.45f, -3.1f), 0.45f);
        RodaKendaraan(k, t, new Vector3(-1.05f, 0.45f, -3.1f), 0.45f);
        PasangSorot(k, t, 3.6f, 0.95f);
        return k;
    }

    void PasangSorot(Kendaraan k, Transform t, float z, float y)
    {
        var go = new GameObject("SorotKendaraan");
        go.transform.SetParent(t, false);
        go.transform.localPosition = new Vector3(0f, y, z);
        go.transform.localRotation = Quaternion.identity;
        var sp = go.AddComponent<Light>();
        sp.type = LightType.Spot;
        sp.color = new Color(1f, 0.96f, 0.82f);
        sp.intensity = 0f;
        sp.range = 30f;
        sp.spotAngle = 38f;
        sp.shadows = LightShadows.None;
        k.Sorot = sp;
    }

    static readonly Color[] WarnaMobil =
    {
        new Color(0.85f, 0.86f, 0.88f), new Color(0.12f, 0.12f, 0.14f), new Color(0.7f, 0.12f, 0.12f),
        new Color(0.15f, 0.3f, 0.65f), new Color(0.55f, 0.57f, 0.6f), new Color(0.85f, 0.6f, 0.15f),
    };

    void Spawn()
    {
        int arah = Random.value < 0.5f ? 1 : -1;
        float x = arah > 0 ? -1.75f : 1.75f;
        float z = arah > 0 ? -160f : 160f;
        // jangan spawn menumpuk
        foreach (var lain in aktif)
            if (lain.Arah == arah && Mathf.Abs(lain.Akar.position.z - z) < 18f) return;
        Kendaraan k;
        float r = Random.value;
        var warna = WarnaMobil[Random.Range(0, WarnaMobil.Length)];
        if (r < 0.5f) k = BuatMobil(arah, warna);
        else if (r < 0.8f) k = BuatMotor(arah, warna);
        else k = BuatTruk(arah, warna);
        k.Akar.position = new Vector3(x, 0.02f, z);
        k.Akar.rotation = Quaternion.Euler(0f, arah > 0 ? 0f : 180f, 0f);
        k.Kecepatan = k.KecepatanTarget;
        aktif.Add(k);
    }

    bool PerlintasanTertutupUntukKendaraan()
    {
        if (perlintasan != null && perlintasan.Status != CrossingController.StatusPalang.Terbuka) return true;
        if (jadwal != null && jadwal.KeretaDiPerlintasan) return true;
        if (jadwal != null && jadwal.PeringatanAktif) return true;
        return false;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        timerSpawn -= dt;
        if (timerSpawn <= 0f)
        {
            timerSpawn = Random.Range(4f, 9f);
            if (aktif.Count < MaksAktif) Spawn();
        }

        bool lampuNyala = WaktuHariManager.GelapAktif || HujanAktif;
        bool tertutup = PerlintasanTertutupUntukKendaraan();

        for (int i = aktif.Count - 1; i >= 0; i--)
        {
            var k = aktif[i];
            Vector3 pos = k.Akar.position;
            float zDepan = pos.z + k.Arah * k.Panjang / 2f;
            float target = k.KecepatanTarget * (HujanAktif ? 0.8f : 1f);

            // berhenti di garis perlintasan
            float jarakGaris = (k.Arah > 0 ? -GarisBerhenti : GarisBerhenti) - zDepan;
            jarakGaris *= k.Arah;
            bool sebelumGaris = jarakGaris > -0.5f && (k.Arah > 0 ? pos.z < 0f : pos.z > 0f);
            if (tertutup && sebelumGaris)
                target = Mathf.Min(target, Mathf.Sqrt(2f * 3.5f * Mathf.Max(0f, jarakGaris - 0.3f)));

            // jaga jarak antre dengan kendaraan di depan (arah sama)
            foreach (var lain in aktif)
            {
                if (lain == k || lain.Arah != k.Arah) continue;
                float celah = (lain.Akar.position.z - lain.Arah * lain.Panjang / 2f - zDepan) * k.Arah;
                if (celah > 0f && celah < 8f)
                    target = Mathf.Min(target, Mathf.Sqrt(2f * 3.5f * Mathf.Max(0f, celah - 2.2f)));
            }

            // berhenti untuk pemain di depan
            if (pemain != null)
            {
                Vector3 pp = pemain.position;
                float jarakPemain = (pp.z - zDepan) * k.Arah;
                if (jarakPemain > 0f && jarakPemain < 6f && Mathf.Abs(pp.x - pos.x) < 1.6f)
                    target = Mathf.Min(target, Mathf.Sqrt(2f * 3.5f * Mathf.Max(0f, jarakPemain - 1.2f)));
            }

            k.Kecepatan = k.Kecepatan < target
                ? Mathf.Min(target, k.Kecepatan + 2.2f * dt)
                : Mathf.Max(target, k.Kecepatan - 4.5f * dt);
            pos.z += k.Arah * k.Kecepatan * dt;
            k.Akar.position = pos;
            k.rotasiRoda += k.Kecepatan / 0.32f * Mathf.Rad2Deg * dt;
            foreach (var roda in k.Roda)
                if (roda != null) roda.localRotation = Quaternion.Euler(k.rotasiRoda, 0f, 0f);
            if (k.Sorot != null) k.Sorot.intensity = lampuNyala ? (WaktuHariManager.MalamAktif ? 3.2f : 1.8f) : 0f;
            if (k.LampuDepan != null)
                foreach (var lr in k.LampuDepan)
                    if (lr != null) lr.material = lampuNyala ? Mat("LampuMobilNyala", new Color(1f, 0.96f, 0.8f), 0f, 0.5f, 2.2f) : Mat("LampuMobil", new Color(1f, 0.96f, 0.8f));

            if (Mathf.Abs(pos.z) > 172f)
            {
                Destroy(k.Akar.gameObject);
                aktif.RemoveAt(i);
            }
        }
    }

    // ---------- API untuk uji ----------
    public void PaksaSpawnSatu()
    {
        if (aktif.Count == 0) Spawn();
    }

    public float KecepatanKendaraanPertama() => aktif.Count > 0 ? aktif[0].Kecepatan : -1f;
    public float PosisiZKendaraanPertama() => aktif.Count > 0 ? aktif[0].Akar.position.z : 999f;
}
