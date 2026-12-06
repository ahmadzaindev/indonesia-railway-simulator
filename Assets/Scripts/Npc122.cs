// Npc122.cs — NPC pejalan kaki & penumpang stasiun 1.2.2.
// Pejalan kaki berjalan di trotoar, menunggu di tepi perlintasan saat kereta datang/palang tertutup,
// menyeberang saat aman. Penumpang ±15 di peron: berdiri, duduk, berjalan pelan, naik-turun kereta.
using System.Collections.Generic;
using UnityEngine;

public class Npc122 : MonoBehaviour
{
    class Orang
    {
        public Transform Akar;
        public Transform Badan;
        public Transform LenganKiri, LenganKanan, KakiKiri, KakiKanan;
        public float Kecepatan = 1.2f;
        public float FaseJalan;
        public bool SedangJalan;
        public Vector3 Tujuan;
        public int Keadaan;      // pejalan: 0 jalan, 1 menunggu menyeberang, 2 menyeberang
        public int ArahJalan = 1;
        public float SisiX = 4.35f;
        public float TimerDiam;
        public bool Penumpang;
        public int PeranPenumpang; // 0 berdiri, 1 duduk, 2 jalan-jalan, 3 naik kereta, 4 turun kereta
        public Vector3 Rumah;
        public bool Tersembunyi;
    }

    readonly List<Orang> pejalan = new List<Orang>();
    readonly List<Orang> penumpang = new List<Orang>();
    readonly Dictionary<string, Material> bahan = new Dictionary<string, Material>();
    JadwalKereta122 jadwal;
    CrossingController perlintasan;
    Transform pemain;
    RefDunia122 dunia;
    float timerSpawn = 2f;
    const int MaksPejalan = 10;

    public int JumlahPejalan => pejalan.Count;
    public int JumlahPenumpang => penumpang.Count;
    public bool AdaPejalanMenunggu
    {
        get { foreach (var o in pejalan) if (o.Keadaan == 1) return true; return false; }
    }

    public void Inisialisasi(JadwalKereta122 jadwalRef, CrossingController perlintasanRef, Transform pemainRef, RefDunia122 duniaRef)
    {
        jadwal = jadwalRef;
        perlintasan = perlintasanRef;
        pemain = pemainRef;
        dunia = duniaRef;
        BuatPenumpangStasiun();
    }

    Material Mat(string nama, Color warna)
    {
        if (bahan.TryGetValue(nama, out var m)) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.color = warna;
        m.SetFloat("_Smoothness", 0.35f);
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

    Orang BuatOrang(int varian)
    {
        var akar = new GameObject("NpcOrang");
        var o = new Orang { Akar = akar.transform, Kecepatan = Random.Range(1.0f, 1.5f) };
        var badan = new GameObject("Badan");
        badan.transform.SetParent(akar.transform, false);
        o.Badan = badan.transform;
        var kulit = Mat("KulitNpc", new Color(0.72f, 0.52f, 0.38f));
        Color[] warnaBaju = { new Color(0.25f, 0.4f, 0.65f), new Color(0.7f, 0.35f, 0.3f), new Color(0.3f, 0.55f, 0.35f), new Color(0.85f, 0.7f, 0.3f), new Color(0.55f, 0.35f, 0.6f) };
        var baju = Mat("BajuNpc" + varian, warnaBaju[varian % warnaBaju.Length]);
        var celana = Mat("CelanaNpc", new Color(0.2f, 0.2f, 0.28f));
        Kotak(badan.transform, "Torso", new Vector3(0f, 1.12f, 0f), new Vector3(0.42f, 0.58f, 0.24f), baju);
        var kepala = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        kepala.name = "Kepala";
        kepala.transform.SetParent(badan.transform, false);
        kepala.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        kepala.transform.localScale = Vector3.one * 0.27f;
        kepala.GetComponent<MeshRenderer>().sharedMaterial = kulit;
        Object.Destroy(kepala.GetComponent<SphereCollider>());
        if (varian % 4 == 1) // ibu berkerudung
        {
            var kerudung = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            kerudung.name = "Kerudung";
            kerudung.transform.SetParent(badan.transform, false);
            kerudung.transform.localPosition = new Vector3(0f, 1.64f, -0.02f);
            kerudung.transform.localScale = new Vector3(0.33f, 0.38f, 0.33f);
            kerudung.GetComponent<MeshRenderer>().sharedMaterial = Mat("KerudungNpc", new Color(0.85f, 0.6f, 0.65f));
            Object.Destroy(kerudung.GetComponent<SphereCollider>());
        }
        else if (varian % 4 == 0) // bapak berpeci
        {
            var peci = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            peci.name = "Peci";
            peci.transform.SetParent(badan.transform, false);
            peci.transform.localPosition = new Vector3(0f, 1.75f, 0f);
            peci.transform.localScale = new Vector3(0.26f, 0.05f, 0.26f);
            peci.GetComponent<MeshRenderer>().sharedMaterial = Mat("PeciNpc", new Color(0.08f, 0.08f, 0.1f));
            Object.Destroy(peci.GetComponent<CapsuleCollider>());
        }
        o.LenganKiri = BuatAnggota(badan.transform, "LenganKiri", new Vector3(-0.27f, 1.36f, 0f), new Vector3(0.1f, 0.52f, 0.1f), baju);
        o.LenganKanan = BuatAnggota(badan.transform, "LenganKanan", new Vector3(0.27f, 1.36f, 0f), new Vector3(0.1f, 0.52f, 0.1f), baju);
        o.KakiKiri = BuatAnggota(badan.transform, "KakiKiri", new Vector3(-0.11f, 0.84f, 0f), new Vector3(0.13f, 0.8f, 0.13f), celana);
        o.KakiKanan = BuatAnggota(badan.transform, "KakiKanan", new Vector3(0.11f, 0.84f, 0f), new Vector3(0.13f, 0.8f, 0.13f), celana);
        if (varian % 4 == 3) // pedagang dengan gerobak kecil
        {
            var gerobak = new GameObject("Gerobak");
            gerobak.transform.SetParent(akar.transform, false);
            gerobak.transform.localPosition = new Vector3(0f, 0f, 0.85f);
            Kotak(gerobak.transform, "BakGerobak", new Vector3(0f, 0.55f, 0f), new Vector3(0.8f, 0.5f, 0.7f), Mat("KayuGerobak", new Color(0.5f, 0.36f, 0.22f)));
            Kotak(gerobak.transform, "AtapGerobak", new Vector3(0f, 1.05f, 0f), new Vector3(0.9f, 0.05f, 0.8f), Mat("TerpalGerobak", new Color(0.2f, 0.45f, 0.6f)));
        }
        return o;
    }

    Transform BuatAnggota(Transform induk, string nama, Vector3 poros, Vector3 ukuran, Material mat)
    {
        var porosGo = new GameObject(nama);
        porosGo.transform.SetParent(induk, false);
        porosGo.transform.localPosition = poros;
        Kotak(porosGo.transform, nama + "Isi", new Vector3(0f, -ukuran.y / 2f, 0f), ukuran, mat);
        return porosGo.transform;
    }

    void AnimasiJalan(Orang o, bool jalan, float dt)
    {
        o.SedangJalan = jalan;
        if (jalan)
        {
            o.FaseJalan += dt * o.Kecepatan * 3.4f;
            float ayun = Mathf.Sin(o.FaseJalan) * 26f;
            o.KakiKiri.localRotation = Quaternion.Euler(ayun, 0f, 0f);
            o.KakiKanan.localRotation = Quaternion.Euler(-ayun, 0f, 0f);
            o.LenganKiri.localRotation = Quaternion.Euler(-ayun * 0.8f, 0f, 0f);
            o.LenganKanan.localRotation = Quaternion.Euler(ayun * 0.8f, 0f, 0f);
            o.Badan.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(o.FaseJalan)) * 0.04f, 0f);
        }
        else
        {
            o.KakiKiri.localRotation = Quaternion.identity;
            o.KakiKanan.localRotation = Quaternion.identity;
            o.LenganKiri.localRotation = Quaternion.identity;
            o.LenganKanan.localRotation = Quaternion.identity;
            o.Badan.localPosition = Vector3.zero;
        }
    }

    bool PerlintasanTidakAman()
    {
        if (jadwal.PeringatanAktif || jadwal.KeretaDiPerlintasan) return true;
        if (perlintasan.Status != CrossingController.StatusPalang.Terbuka) return true;
        return false;
    }

    void SpawnPejalan()
    {
        var o = BuatOrang(Random.Range(0, 8));
        o.ArahJalan = Random.value < 0.5f ? 1 : -1;
        o.SisiX = Random.value < 0.5f ? 4.35f : -4.35f;
        float z = o.ArahJalan > 0 ? -72f : 72f;
        o.Akar.position = new Vector3(o.SisiX, 0.14f, z);
        o.Keadaan = 0;
        pejalan.Add(o);
    }

    void BuatPenumpangStasiun()
    {
        float[] peronZ = { 3.2f, -9.6f, 9.6f, -3.2f, 16f, -29.8f };
        for (int i = 0; i < 15; i++)
        {
            var o = BuatOrang(i);
            o.Penumpang = true;
            float z = peronZ[i % peronZ.Length];
            float x = Random.Range(140f, 188f);
            o.Rumah = new Vector3(x, 0.55f, z);
            o.Akar.position = o.Rumah;
            o.Akar.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            if (i % 3 == 1 && dunia.PosisiBangkuPeron.Count > 0)
            {
                o.PeranPenumpang = 1;
                var bk = dunia.PosisiBangkuPeron[i % dunia.PosisiBangkuPeron.Count];
                o.Rumah = bk + new Vector3(Random.Range(-0.5f, 0.5f), 0f, 0f);
                o.Akar.position = o.Rumah;
                PoseDuduk(o);
            }
            else if (i % 3 == 2) o.PeranPenumpang = 2;
            else o.PeranPenumpang = 0;
            penumpang.Add(o);
        }
    }

    void PoseDuduk(Orang o)
    {
        o.Badan.localPosition = new Vector3(0f, -0.44f, 0f);
        o.KakiKiri.localRotation = Quaternion.Euler(-82f, 0f, 0f);
        o.KakiKanan.localRotation = Quaternion.Euler(-82f, 0f, 0f);
    }

    public void PenumpangNaikTurun(int jalur)
    {
        float zJalur = JadwalKereta122.ZJalur(jalur);
        float zPeron = zJalur + (jalur < 5 ? 3.2f : -3.2f);
        int naik = 0;
        foreach (var o in penumpang)
        {
            if (naik >= 4) break;
            if (o.PeranPenumpang == 1 || o.Tersembunyi) continue;
            o.PeranPenumpang = 3;
            o.Tujuan = new Vector3(Random.Range(150f, 175f), 0.55f, zPeron + (jalur < 5 ? -1.1f : 1.1f));
            naik++;
        }
        int turun = 0;
        foreach (var o in penumpang)
        {
            if (turun >= 3) break;
            if (!o.Tersembunyi) continue;
            o.Tersembunyi = false;
            o.Akar.gameObject.SetActive(true);
            o.Akar.position = new Vector3(Random.Range(152f, 172f), 0.55f, zPeron + (jalur < 5 ? -1.1f : 1.1f));
            o.PeranPenumpang = 4;
            o.Tujuan = o.Rumah;
            turun++;
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;
        timerSpawn -= dt;
        if (timerSpawn <= 0f)
        {
            timerSpawn = Random.Range(3f, 7f);
            if (pejalan.Count < MaksPejalan) SpawnPejalan();
        }
        PerbaruiPejalan(dt);
        PerbaruiPenumpang(dt);
    }

    void PerbaruiPejalan(float dt)
    {
        bool tidakAman = PerlintasanTidakAman();
        for (int i = pejalan.Count - 1; i >= 0; i--)
        {
            var o = pejalan[i];
            Vector3 pos = o.Akar.position;
            bool jalan = true;
            float zTunggu = o.ArahJalan > 0 ? -6.8f : 6.8f;

            if (o.Keadaan == 0)
            {
                // mendekati perlintasan?
                float jarakKeTunggu = (zTunggu - pos.z) * o.ArahJalan;
                if (jarakKeTunggu < 3f && jarakKeTunggu > -1f && tidakAman)
                {
                    o.Keadaan = 1;
                    jalan = false;
                }
                else if (jarakKeTunggu <= 0f && Mathf.Abs(pos.z) < 6.5f)
                {
                    o.Keadaan = 2;
                }
            }
            else if (o.Keadaan == 1)
            {
                jalan = false;
                pos.z = Mathf.MoveTowards(pos.z, zTunggu, dt * o.Kecepatan);
                if (!tidakAman) o.Keadaan = 2;
            }
            else if (o.Keadaan == 2)
            {
                // menyeberang di tepi dek, lalu kembali ke trotoar
                float xTarget = o.SisiX > 0 ? 3.4f : -3.4f;
                pos.x = Mathf.MoveTowards(pos.x, xTarget, dt * 1.2f);
                if (Mathf.Abs(pos.z) > 6.5f)
                {
                    pos.x = Mathf.MoveTowards(pos.x, o.SisiX, dt * 1.2f);
                    if (Mathf.Abs(pos.x - o.SisiX) < 0.05f) o.Keadaan = 0;
                }
            }

            // berhenti bila terhalang pemain / pejalan lain di depan
            if (jalan && pemain != null)
            {
                Vector3 pp = pemain.position;
                if (Mathf.Abs(pp.x - pos.x) < 0.8f && (pp.z - pos.z) * o.ArahJalan > 0f && (pp.z - pos.z) * o.ArahJalan < 1.2f)
                    jalan = false;
            }
            if (jalan)
            {
                pos.z += o.ArahJalan * o.Kecepatan * dt;
                o.Akar.rotation = Quaternion.Euler(0f, o.ArahJalan > 0 ? 0f : 180f, 0f);
            }
            pos.y = Mathf.Abs(pos.z) < 5.2f ? 0.42f : 0.14f;
            o.Akar.position = pos;
            AnimasiJalan(o, jalan, dt);
            if (Mathf.Abs(pos.z) > 76f)
            {
                Destroy(o.Akar.gameObject);
                pejalan.RemoveAt(i);
            }
        }
    }

    void PerbaruiPenumpang(float dt)
    {
        foreach (var o in penumpang)
        {
            if (o.Tersembunyi) continue;
            Vector3 pos = o.Akar.position;
            bool jalan = false;
            if (o.PeranPenumpang == 2)
            {
                o.TimerDiam -= dt;
                if (o.TimerDiam <= 0f)
                {
                    o.Tujuan = new Vector3(Random.Range(138f, 190f), 0.55f, o.Rumah.z + Random.Range(-0.8f, 0.8f));
                    o.TimerDiam = Random.Range(4f, 9f);
                }
                if (Vector3.Distance(pos, o.Tujuan) > 0.3f) jalan = true;
            }
            else if (o.PeranPenumpang == 3 || o.PeranPenumpang == 4)
            {
                if (Vector3.Distance(pos, o.Tujuan) > 0.25f) jalan = true;
                else
                {
                    if (o.PeranPenumpang == 3)
                    {
                        o.Tersembunyi = true;
                        o.Akar.gameObject.SetActive(false);
                    }
                    else o.PeranPenumpang = 0;
                }
            }
            if (jalan)
            {
                Vector3 arah = (o.Tujuan - pos);
                arah.y = 0f;
                if (arah.sqrMagnitude > 0.01f)
                {
                    o.Akar.rotation = Quaternion.LookRotation(arah.normalized);
                    pos += arah.normalized * o.Kecepatan * 0.8f * dt;
                    pos.y = 0.55f;
                    o.Akar.position = pos;
                }
            }
            if (o.PeranPenumpang != 1) AnimasiJalan(o, jalan, dt);
        }
    }

    // ---------- API untuk uji ----------
    public void PaksaSpawnPejalanDekatPerlintasan()
    {
        var o = BuatOrang(0);
        o.ArahJalan = 1;
        o.SisiX = 4.35f;
        o.Akar.position = new Vector3(4.35f, 0.14f, -8.5f);
        o.Keadaan = 0;
        pejalan.Add(o);
    }

    public bool PejalanMenyeberang()
    {
        foreach (var o in pejalan)
            if (o.Keadaan == 2 || (o.Keadaan == 0 && Mathf.Abs(o.Akar.position.z) < 6f)) return true;
        return false;
    }
}
