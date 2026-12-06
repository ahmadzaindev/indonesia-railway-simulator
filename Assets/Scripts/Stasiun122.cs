// Stasiun122.cs — Membangun dunia 1.2.2 di runtime: emplasemen Stasiun Zain 9 jalur + peron,
// tanda fisik KERETA DATANG, panel saklar pos, genset, bendera merah, bangku, titik kotoran,
// lampu jalan & peron. Semua objek interaktif diberi komponen ObjekInteraksi122 (pencet objek).
using System.Collections.Generic;
using UnityEngine;

public class ObjekInteraksi122 : MonoBehaviour
{
    public string Id = "";
    public Renderer Sorotan;          // renderer yang berdenyut saat pemain dekat
    public Material BahanSorotan;     // instance material untuk denyut emisi
    public float JarakInteraksi = 3.5f;
}

public class RefDunia122
{
    public readonly List<ObjekInteraksi122> Interaksi = new List<ObjekInteraksi122>();
    public readonly List<Light> LampuPeron = new List<Light>();
    public readonly List<Light> LampuJalan = new List<Light>();
    public Light LampuPos;
    public Material BahanKepalaLampuPeron;
    public Material BahanKepalaLampuJalan;
    public Material BahanJendelaStasiun;
    // tanda KERETA DATANG
    public TextMesh TeksTanda;
    public TextMesh TeksTandaBelakang;
    public Material BahanPanelTanda;
    public Material BahanLampuTandaKiri;
    public Material BahanLampuTandaKanan;
    public TextMesh PapanInfoStasiun;
    // panel pos
    public Transform TuasPalang;
    public Transform TuasSirene;
    public Material BahanLampuSaklarPalang;
    public Material BahanLampuSaklarSirene;
    // genset
    public Material BahanLampuGenset;
    public AudioSource SumberGenset;
    // bendera merah
    public GameObject BenderaAkar;
    public Transform BenderaDinding;
    public Material BahanBendera;
    // bangku & kotoran
    public readonly List<(Vector3 posisi, Quaternion rotasi, string id)> Bangku = new List<(Vector3, Quaternion, string)>();
    public readonly List<(GameObject akar, string id)> Kotoran = new List<(GameObject, string)>();
    public readonly List<Vector3> PosisiBangkuPeron = new List<Vector3>();
}

public static class Stasiun122
{
    static readonly Dictionary<string, Material> Bahan = new Dictionary<string, Material>();

    static Material Mat(string nama, Color warna, float metalik = 0f, float halus = 0.4f, float emisi = 0f)
    {
        if (Bahan.TryGetValue(nama, out var m)) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.color = warna;
        m.SetFloat("_Metallic", metalik);
        m.SetFloat("_Smoothness", halus);
        if (emisi > 0f)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", warna * emisi);
        }
        Bahan[nama] = m;
        return m;
    }

    static Material MatInstance(Color warna, float emisi = 0f)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.color = warna;
        m.SetFloat("_Smoothness", 0.45f);
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", warna * emisi);
        return m;
    }

    static GameObject Kotak(Transform induk, string nama, Vector3 pos, Vector3 ukuran, Material mat, bool collider = false)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nama;
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localScale = ukuran;
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        if (!collider) Object.Destroy(go.GetComponent<BoxCollider>());
        return go;
    }

    static GameObject Silinder(Transform induk, string nama, Vector3 pos, float radius, float tinggi, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = nama;
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localScale = new Vector3(radius * 2f, tinggi / 2f, radius * 2f);
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        Object.Destroy(go.GetComponent<CapsuleCollider>());
        return go;
    }

    static TextMesh Teks(Transform induk, string nama, string isi, Vector3 pos, float ukuran, Color warna, float rotY = 0f)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        var tm = go.AddComponent<TextMesh>();
        tm.text = isi;
        tm.fontSize = 96;
        tm.characterSize = ukuran * 0.03f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = warna;
        go.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return tm;
    }

    static ObjekInteraksi122 TambahInteraksi(RefDunia122 r, GameObject go, string id, float jarak = 3.5f)
    {
        var oi = go.AddComponent<ObjekInteraksi122>();
        oi.Id = id;
        oi.JarakInteraksi = jarak;
        var rend = go.GetComponent<Renderer>();
        if (rend != null)
        {
            oi.BahanSorotan = new Material(rend.sharedMaterial);
            oi.BahanSorotan.EnableKeyword("_EMISSION");
            rend.material = oi.BahanSorotan;
            oi.Sorotan = rend;
        }
        if (go.GetComponent<Collider>() == null) go.AddComponent<BoxCollider>();
        r.Interaksi.Add(oi);
        return oi;
    }

    public static RefDunia122 Bangun()
    {
        var r = new RefDunia122();
        var akar = new GameObject("Dunia122").transform;
        BangunEmplasemen(r, akar);
        BangunTandaKeretaDatang(r, akar);
        BangunLampuJalan(r, akar);
        BangunPanelPos(r);
        BangunGenset(r, akar);
        BangunBendera(r);
        BangunBangku(r, akar);
        BangunKotoran(r, akar);
        // pintu pos bisa dilewati pemain
        var daunPintu = GameObject.Find("DaunPintu");
        if (daunPintu != null)
        {
            var col = daunPintu.GetComponent<Collider>();
            if (col != null) col.enabled = false;
            daunPintu.transform.localRotation = Quaternion.Euler(0f, -70f, 0f);
        }
        var lampuPosGo = GameObject.Find("LampuInteriorPos");
        if (lampuPosGo != null) r.LampuPos = lampuPosGo.GetComponent<Light>();
        return r;
    }

    static void BangunEmplasemen(RefDunia122 r, Transform akar)
    {
        var emplasemen = new GameObject("EmplasemenStasiunZain");
        emplasemen.transform.SetParent(akar, false);
        var e = emplasemen.transform;

        // alas wesel (di bawah kurva percabangan)
        Kotak(e, "AlasWesel", new Vector3(114f, 0.095f, 0f), new Vector3(40f, 0.19f, 62f), RelRapi122.BahanBalas, collider: true);

        // 9 jalur: jalur 5 adalah jalur utama (sudah dibangun di scene), sisanya dibangun rapi di sini
        for (int k = 1; k <= 9; k++)
        {
            if (k == 5) continue;
            float z = JadwalKereta122.ZJalur(k);
            RelRapi122.BangunJalurLurus(e, "Jalur" + k, 132f, 205f, z);
            RelRapi122.BangunJalurWesel(e, "Wesel" + k, z);
            RelRapi122.BangunWeselVisual(e, 100f + Mathf.Abs(k - 5) * 3f, z);
            // penahan ujung jalur
            Kotak(e, "PenahanJalur" + k, new Vector3(203f, 0.8f, z), new Vector3(0.5f, 1.2f, 2.4f), Mat("PenahanMerah", new Color(0.6f, 0.12f, 0.1f)));
        }

        // peron pulau di antara jalur + peron tepi
        var betonPeron = Mat("BetonPeron", new Color(0.58f, 0.59f, 0.61f), 0f, 0.35f);
        var tepiPeron = Mat("TepiPeron", new Color(0.30f, 0.31f, 0.33f), 0f, 0.4f);
        var garisKuning = Mat("GarisKuningPeron", new Color(0.9f, 0.75f, 0.15f), 0f, 0.3f);
        float[] pusatPulau = { -22.4f, -16f, -9.6f, -3.2f, 3.2f, 9.6f, 16f, 22.4f };
        foreach (float zc in pusatPulau)
        {
            Kotak(e, "PeronPulau", new Vector3(163f, 0.275f, zc), new Vector3(66f, 0.55f, 2.6f), betonPeron, collider: true);
            Kotak(e, "TepiPeronA", new Vector3(163f, 0.56f, zc - 1.18f), new Vector3(66f, 0.02f, 0.24f), tepiPeron);
            Kotak(e, "TepiPeronB", new Vector3(163f, 0.56f, zc + 1.18f), new Vector3(66f, 0.02f, 0.24f), tepiPeron);
            Kotak(e, "GarisKuningA", new Vector3(163f, 0.565f, zc - 0.85f), new Vector3(66f, 0.012f, 0.12f), garisKuning);
            Kotak(e, "GarisKuningB", new Vector3(163f, 0.565f, zc + 0.85f), new Vector3(66f, 0.012f, 0.12f), garisKuning);
        }
        foreach (float tanda in new[] { -1f, 1f })
        {
            Kotak(e, "PeronTepi", new Vector3(163f, 0.275f, tanda * 29.8f), new Vector3(66f, 0.55f, 3.6f), betonPeron, collider: true);
            Kotak(e, "GarisKuningTepi", new Vector3(163f, 0.565f, tanda * 28.6f), new Vector3(66f, 0.012f, 0.12f), garisKuning);
        }

        // kanopi peron
        var atapKanopi = Mat("KanopiStasiun", new Color(0.16f, 0.28f, 0.45f), 0.3f, 0.5f);
        Kotak(e, "Kanopi", new Vector3(163f, 5.3f, 0f), new Vector3(58f, 0.16f, 42f), atapKanopi);
        Kotak(e, "LisKanopi", new Vector3(163f, 5.16f, -21f), new Vector3(58f, 0.3f, 0.12f), Mat("MerahKAI122", new Color(0.78f, 0.10f, 0.12f)));
        Kotak(e, "LisKanopi2", new Vector3(163f, 5.16f, 21f), new Vector3(58f, 0.3f, 0.12f), Mat("MerahKAI122", new Color(0.78f, 0.10f, 0.12f)));
        var tiangMat = Mat("TiangBaja", new Color(0.4f, 0.42f, 0.45f), 0.6f, 0.5f);
        foreach (float zc in new[] { -9.6f, 9.6f, -22.4f, 22.4f })
            for (float x = 138f; x <= 190f; x += 13f)
                Silinder(e, "TiangKanopi", new Vector3(x, 2.9f, zc), 0.09f, 4.7f, tiangMat);

        // gedung stasiun
        var gedung = new GameObject("GedungStasiunZain");
        gedung.transform.SetParent(e, false);
        gedung.transform.localPosition = new Vector3(163f, 0f, -35f);
        var g = gedung.transform;
        var dinding = Mat("DindingStasiun", new Color(0.88f, 0.84f, 0.76f), 0f, 0.4f);
        r.BahanJendelaStasiun = MatInstance(new Color(0.65f, 0.75f, 0.85f), 0f);
        Kotak(g, "BadanGedung", new Vector3(0f, 2.5f, 0f), new Vector3(32f, 5f, 8f), dinding, collider: true);
        Kotak(g, "AtapGedung", new Vector3(0f, 5.35f, 0f), new Vector3(34f, 0.35f, 10f), Mat("AtapStasiun", new Color(0.35f, 0.2f, 0.16f)));
        Kotak(g, "LisGedung", new Vector3(0f, 4.6f, 4.05f), new Vector3(32f, 0.5f, 0.1f), Mat("MerahKAI122", new Color(0.78f, 0.10f, 0.12f)));
        for (int i = 0; i < 6; i++)
            Kotak(g, "JendelaStasiun", new Vector3(-12.5f + i * 5f, 2.6f, 4.02f), new Vector3(2.6f, 1.8f, 0.06f), r.BahanJendelaStasiun);
        Kotak(g, "PintuStasiun", new Vector3(0f, 1.4f, 4.02f), new Vector3(3f, 2.8f, 0.08f), Mat("PintuStasiun", new Color(0.2f, 0.3f, 0.45f)));
        Teks(g, "NamaStasiun", "STASIUN ZAIN", new Vector3(0f, 5.9f, 4.4f), 2.6f, Color.white, 180f);
        Teks(g, "NamaStasiunBelakang", "STASIUN ZAIN", new Vector3(0f, 5.9f, -4.4f), 2.6f, Color.white, 0f);

        // papan nomor jalur 1-9
        var papanNomor = Mat("PapanNomor", new Color(0.95f, 0.95f, 0.96f), 0f, 0.4f);
        for (int k = 1; k <= 9; k++)
        {
            float z = JadwalKereta122.ZJalur(k);
            float zPapan = z + (k < 5 ? 2.6f : -2.6f);
            Silinder(e, "TiangNomor" + k, new Vector3(133.5f, 1.4f, zPapan), 0.05f, 2.8f, tiangMat);
            Kotak(e, "PapanNomor" + k, new Vector3(133.5f, 2.9f, zPapan), new Vector3(0.08f, 0.8f, 0.8f), papanNomor);
            Teks(e, "TeksNomor" + k, k.ToString(), new Vector3(133.44f, 2.9f, zPapan), 1.4f, new Color(0.08f, 0.1f, 0.2f), -90f);
        }

        // papan info stasiun
        Silinder(e, "TiangInfoA", new Vector3(146f, 1.8f, -29.8f), 0.06f, 3.6f, tiangMat);
        Silinder(e, "TiangInfoB", new Vector3(152f, 1.8f, -29.8f), 0.06f, 3.6f, tiangMat);
        Kotak(e, "PapanInfo", new Vector3(149f, 3.6f, -29.8f), new Vector3(6.4f, 1.1f, 0.1f), Mat("PapanInfoGelap", new Color(0.05f, 0.08f, 0.14f)));
        r.PapanInfoStasiun = Teks(e, "TeksPapanInfo", "STASIUN ZAIN", new Vector3(149f, 3.6f, -29.72f), 1.5f, new Color(1f, 0.85f, 0.3f));

        // lampu peron
        r.BahanKepalaLampuPeron = MatInstance(new Color(1f, 0.95f, 0.8f), 0f);
        foreach (float zc in new[] { -9.6f, 9.6f, -22.4f, 22.4f })
            foreach (float x in new[] { 144f, 163f, 182f })
            {
                Silinder(e, "TiangLampuPeron", new Vector3(x, 2.2f, zc), 0.06f, 3.3f, tiangMat);
                Kotak(e, "KepalaLampuPeron", new Vector3(x, 3.9f, zc), new Vector3(0.5f, 0.12f, 0.24f), r.BahanKepalaLampuPeron);
                var lgo = new GameObject("LampuPeron");
                lgo.transform.SetParent(e, false);
                lgo.transform.localPosition = new Vector3(x, 3.8f, zc);
                var li = lgo.AddComponent<Light>();
                li.type = LightType.Point;
                li.color = new Color(1f, 0.93f, 0.78f);
                li.range = 22f;
                li.intensity = 0f;
                li.shadows = LightShadows.None;
                r.LampuPeron.Add(li);
            }

        // portal katenari di atas emplasemen
        foreach (float x in new[] { 140f, 163f, 186f })
        {
            Silinder(e, "MastKatenari", new Vector3(x, 3f, -27f), 0.1f, 6f, tiangMat);
            Silinder(e, "MastKatenari2", new Vector3(x, 3f, 27f), 0.1f, 6f, tiangMat);
            Kotak(e, "BalokKatenari", new Vector3(x, 6.1f, 0f), new Vector3(0.18f, 0.18f, 55f), tiangMat);
        }
        for (int k = 1; k <= 9; k++)
            Kotak(e, "KabelKatenari" + k, new Vector3(163f, 5.7f, JadwalKereta122.ZJalur(k)), new Vector3(62f, 0.03f, 0.03f), Mat("KabelHitam", new Color(0.05f, 0.05f, 0.06f)));

        // pagar tepi emplasemen
        foreach (float tanda in new[] { -1f, 1f })
        {
            Kotak(e, "PagarStasiun", new Vector3(155f, 0.8f, tanda * 32.5f), new Vector3(115f, 0.08f, 0.08f), tiangMat);
            for (float x = 100f; x <= 210f; x += 5.5f)
                Silinder(e, "TiangPagar", new Vector3(x, 0.6f, tanda * 32.5f), 0.04f, 1.2f, tiangMat);
        }
    }

    static void BangunTandaKeretaDatang(RefDunia122 r, Transform akar)
    {
        var tanda = new GameObject("TandaKeretaDatang");
        tanda.transform.SetParent(akar, false);
        tanda.transform.localPosition = new Vector3(6.0f, 0f, -6.6f);
        var t = tanda.transform;
        var tiangMat = Mat("TiangBaja", new Color(0.4f, 0.42f, 0.45f), 0.6f, 0.5f);
        Silinder(t, "TiangTanda", new Vector3(0f, 1.6f, 0f), 0.07f, 3.2f, tiangMat);
        r.BahanPanelTanda = MatInstance(new Color(0.06f, 0.08f, 0.12f), 0f);
        // panel menghadap jalan (sumbu Z): terbaca dari perlintasan & arah selatan
        Kotak(t, "PanelTanda", new Vector3(0f, 3.1f, 0f), new Vector3(3.0f, 1.0f, 0.12f), r.BahanPanelTanda);
        r.TeksTanda = Teks(t, "TeksTanda", "KERETA DATANG", new Vector3(0f, 3.1f, 0.08f), 1.5f, new Color(1f, 0.25f, 0.2f), 180f);
        r.TeksTandaBelakang = Teks(t, "TeksTandaBelakang", "KERETA DATANG", new Vector3(0f, 3.1f, -0.08f), 1.5f, new Color(1f, 0.25f, 0.2f), 0f);
        r.BahanLampuTandaKiri = MatInstance(new Color(0.9f, 0.1f, 0.08f), 0f);
        r.BahanLampuTandaKanan = MatInstance(new Color(0.9f, 0.1f, 0.08f), 0f);
        foreach (float dx in new[] { -1.15f, 1.15f })
        {
            var bola = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bola.name = dx < 0 ? "LampuTandaKiri" : "LampuTandaKanan";
            bola.transform.SetParent(t, false);
            bola.transform.localPosition = new Vector3(dx, 3.85f, 0f);
            bola.transform.localScale = Vector3.one * 0.3f;
            bola.GetComponent<MeshRenderer>().sharedMaterial = dx < 0 ? r.BahanLampuTandaKiri : r.BahanLampuTandaKanan;
            Object.Destroy(bola.GetComponent<SphereCollider>());
        }
        Kotak(t, "AtapTanda", new Vector3(0f, 4.05f, 0f), new Vector3(3.2f, 0.06f, 0.3f), tiangMat);
    }

    static void BangunLampuJalan(RefDunia122 r, Transform akar)
    {
        r.BahanKepalaLampuJalan = MatInstance(new Color(1f, 0.95f, 0.8f), 0f);
        var tiangMat = Mat("TiangBaja", new Color(0.4f, 0.42f, 0.45f), 0.6f, 0.5f);
        foreach (var (x, z) in new[] { (5.6f, -13f), (-5.6f, 13f), (5.6f, 20f), (-5.6f, -20f) })
        {
            Silinder(akar, "TiangLampuJalan", new Vector3(x, 2.25f, z), 0.07f, 4.5f, tiangMat);
            float arahX = x > 0 ? -1f : 1f;
            Kotak(akar, "LenganLampuJalan", new Vector3(x + arahX * 0.7f, 4.5f, z), new Vector3(1.5f, 0.08f, 0.08f), tiangMat);
            Kotak(akar, "KepalaLampuJalan", new Vector3(x + arahX * 1.35f, 4.42f, z), new Vector3(0.55f, 0.1f, 0.26f), r.BahanKepalaLampuJalan);
            var lgo = new GameObject("LampuJalan");
            lgo.transform.SetParent(akar, false);
            lgo.transform.localPosition = new Vector3(x + arahX * 1.35f, 4.3f, z);
            var li = lgo.AddComponent<Light>();
            li.type = LightType.Point;
            li.color = new Color(1f, 0.93f, 0.78f);
            li.range = 20f;
            li.intensity = 0f;
            li.shadows = LightShadows.None;
            r.LampuJalan.Add(li);
        }
    }

    static Transform CariAnak(Transform akar, string nama)
    {
        foreach (var t in akar.GetComponentsInChildren<Transform>(true))
            if (t.gameObject.name == nama) return t;
        return null;
    }

    static void BangunPanelPos(RefDunia122 r)
    {
        var posGo = GameObject.Find("PosPenjaga");
        if (posGo == null) return;
        var pos = posGo.transform;
        // panel saklar di dinding dekat meja kontrol (koordinat lokal pos)
        var panel = new GameObject("PanelSaklarPos");
        panel.transform.SetParent(pos, false);
        panel.transform.localPosition = new Vector3(1.42f, 1.45f, -1.0f);
        panel.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
        var p = panel.transform;
        Kotak(p, "KotakPanel", new Vector3(0f, 0f, -0.03f), new Vector3(0.85f, 0.55f, 0.06f), Mat("PanelAbu", new Color(0.25f, 0.27f, 0.30f), 0.3f, 0.5f));
        r.BahanLampuSaklarPalang = MatInstance(new Color(0.9f, 0.15f, 0.1f), 0f);
        r.BahanLampuSaklarSirene = MatInstance(new Color(0.95f, 0.75f, 0.15f), 0f);
        // saklar PALANG (kiri)
        var saklarPalang = Kotak(p, "SaklarPalang", new Vector3(-0.22f, -0.05f, 0.02f), new Vector3(0.16f, 0.24f, 0.05f), Mat("SaklarHitam", new Color(0.08f, 0.08f, 0.09f)), collider: true);
        r.TuasPalang = Kotak(saklarPalang.transform, "TuasPalang", new Vector3(0f, 0.05f, 0.05f), new Vector3(0.07f, 0.16f, 0.05f), Mat("TuasMerah", new Color(0.8f, 0.15f, 0.12f))).transform;
        Kotak(p, "LampuSaklarPalang", new Vector3(-0.22f, 0.17f, 0.02f), new Vector3(0.09f, 0.09f, 0.03f), r.BahanLampuSaklarPalang);
        Teks(p, "LabelPalang", "PALANG", new Vector3(-0.22f, -0.24f, 0.02f), 0.38f, Color.white, 180f);
        // saklar SIRENE (kanan)
        var saklarSirene = Kotak(p, "SaklarSirene", new Vector3(0.22f, -0.05f, 0.02f), new Vector3(0.16f, 0.24f, 0.05f), Mat("SaklarHitam", new Color(0.08f, 0.08f, 0.09f)), collider: true);
        r.TuasSirene = Kotak(saklarSirene.transform, "TuasSirene", new Vector3(0f, 0.05f, 0.05f), new Vector3(0.07f, 0.16f, 0.05f), Mat("TuasKuning", new Color(0.9f, 0.7f, 0.15f))).transform;
        Kotak(p, "LampuSaklarSirene", new Vector3(0.22f, 0.17f, 0.02f), new Vector3(0.09f, 0.09f, 0.03f), r.BahanLampuSaklarSirene);
        Teks(p, "LabelSirene", "SIRENE", new Vector3(0.22f, -0.24f, 0.02f), 0.38f, Color.white, 180f);
        TambahInteraksi(r, saklarPalang, "palang", 2.6f);
        TambahInteraksi(r, saklarSirene, "sirene", 2.6f);

        // panel listrik utama
        var panelListrik = Kotak(pos, "PanelListrikUtama", new Vector3(1.44f, 1.55f, 0.85f), new Vector3(0.06f, 0.7f, 0.5f), Mat("PanelListrikAbu", new Color(0.35f, 0.37f, 0.40f), 0.3f, 0.5f), collider: true);
        Teks(pos, "LabelPanelListrik", "PANEL LISTRIK", new Vector3(1.40f, 1.55f, 0.85f), 0.5f, Color.white, 90f);
        TambahInteraksi(r, panelListrik, "panelListrik", 2.6f);

        // palang fisik bisa dipencet: kotak sentuh tak terlihat di tiap unit palang
        var semuaUnit = new List<Transform>();
        foreach (var t in pos.root.GetComponentsInChildren<Transform>(true))
            if (t.gameObject.name == "UnitPalang") semuaUnit.Add(t);
        foreach (var unit in semuaUnit)
        {
            var sentuh = Kotak(unit, "SentuhPalang", new Vector3(0f, 1.1f, 0f), new Vector3(0.9f, 1.6f, 0.9f), Mat("SentuhTransparan", new Color(1f, 1f, 1f, 0f)), collider: true);
            var rend = sentuh.GetComponent<MeshRenderer>();
            rend.enabled = false;
            var oi = sentuh.AddComponent<ObjekInteraksi122>();
            oi.Id = "palang";
            oi.JarakInteraksi = 3.5f;
            // sorotan pada tiang unit
            var rendUnit = unit.GetComponentInChildren<MeshRenderer>();
            if (rendUnit != null)
            {
                oi.BahanSorotan = new Material(rendUnit.sharedMaterial);
                oi.BahanSorotan.EnableKeyword("_EMISSION");
                rendUnit.material = oi.BahanSorotan;
                oi.Sorotan = rendUnit;
            }
            r.Interaksi.Add(oi);
        }
    }

    static void BangunGenset(RefDunia122 r, Transform akar)
    {
        var genset = new GameObject("GensetPos");
        genset.transform.SetParent(akar, false);
        genset.transform.localPosition = new Vector3(10.3f, 0f, -5.4f);
        genset.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
        var g = genset.transform;
        var bodi = Kotak(g, "BodiGenset", new Vector3(0f, 0.45f, 0f), new Vector3(1.3f, 0.85f, 0.75f), Mat("GensetKuning", new Color(0.85f, 0.65f, 0.15f), 0.2f, 0.5f), collider: true);
        Kotak(g, "KisiGenset", new Vector3(0f, 0.5f, 0.39f), new Vector3(0.9f, 0.5f, 0.03f), Mat("AbuGelap122", new Color(0.16f, 0.17f, 0.19f)));
        Silinder(g, "KnalpotGenset", new Vector3(0.45f, 1.05f, -0.2f), 0.05f, 0.45f, Mat("AbuGelap122", new Color(0.16f, 0.17f, 0.19f)));
        Kotak(g, "TangkiGenset", new Vector3(-0.3f, 0.95f, 0f), new Vector3(0.5f, 0.16f, 0.5f), Mat("TangkiGenset", new Color(0.6f, 0.15f, 0.12f)));
        r.BahanLampuGenset = MatInstance(new Color(0.2f, 0.9f, 0.3f), 0f);
        Kotak(g, "LampuGenset", new Vector3(0.5f, 0.72f, 0.39f), new Vector3(0.1f, 0.1f, 0.03f), r.BahanLampuGenset);
        Teks(g, "LabelGenset", "GENSET", new Vector3(0f, 0.45f, 0.41f), 0.7f, Color.white);
        var sgo = new GameObject("SuaraGenset");
        sgo.transform.SetParent(g, false);
        sgo.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        r.SumberGenset = sgo.AddComponent<AudioSource>();
        r.SumberGenset.clip = AudioSynth.Genset();
        r.SumberGenset.loop = true;
        r.SumberGenset.volume = 0.55f;
        r.SumberGenset.spatialBlend = 0.6f;
        TambahInteraksi(r, bodi, "genset", 3.2f);
    }

    static void BangunBendera(RefDunia122 r)
    {
        var posGo = GameObject.Find("PosPenjaga");
        if (posGo == null) return;
        var dinding = new GameObject("TempatBendera");
        dinding.transform.SetParent(posGo.transform, false);
        dinding.transform.localPosition = new Vector3(-1.40f, 1.55f, 0.6f);
        dinding.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        r.BenderaDinding = dinding.transform;

        var bendera = new GameObject("BenderaMerah");
        bendera.transform.SetParent(dinding.transform, false);
        var b = bendera.transform;
        Silinder(b, "TiangBendera", new Vector3(0f, -0.45f, 0f), 0.02f, 1.15f, Mat("TiangBenderaKayu", new Color(0.4f, 0.28f, 0.16f)));
        r.BahanBendera = MatInstance(new Color(0.85f, 0.08f, 0.08f), 0.25f);
        var kain = Kotak(b, "KainBendera", new Vector3(0.30f, 0.02f, 0f), new Vector3(0.58f, 0.38f, 0.015f), r.BahanBendera, collider: true);
        r.BenderaAkar = bendera;
        TambahInteraksi(r, kain, "bendera", 2.6f);
    }

    static void BangunBangku(RefDunia122 r, Transform akar)
    {
        int idx = 0;
        // kursi pos yang sudah ada
        var kursiPos = GameObject.Find("KursiDudukan");
        if (kursiPos != null)
        {
            var col = kursiPos.AddComponent<BoxCollider>();
            col.size = new Vector3(0.6f, 0.8f, 0.6f);
            col.center = new Vector3(0f, 0.1f, 0f);
            TambahInteraksi(r, kursiPos, "bangku:" + idx, 2.4f);
            var p = kursiPos.transform.position;
            r.Bangku.Add((new Vector3(p.x, 0.05f, p.z), kursiPos.transform.rotation, "bangku:" + idx));
            idx++;
        }
        // bangku teras pos
        var bangkuTeras = BuatBangku(akar, new Vector3(9.8f, 0f, -9.6f), Quaternion.Euler(0f, -90f, 0f));
        TambahInteraksi(r, bangkuTeras, "bangku:" + idx, 2.6f);
        r.Bangku.Add((new Vector3(9.8f, 0.05f, -9.6f), Quaternion.Euler(0f, -90f, 0f), "bangku:" + idx));
        idx++;
        // bangku peron
        foreach (var (x, z) in new[] { (150f, 3.2f), (170f, 3.2f), (155f, -9.6f), (175f, -9.6f), (160f, 16f), (160f, -29.8f) })
        {
            var bk = BuatBangku(akar, new Vector3(x, 0.55f, z), Quaternion.Euler(0f, z > 0 ? 180f : 0f, 0f));
            TambahInteraksi(r, bk, "bangku:" + idx, 2.6f);
            r.Bangku.Add((new Vector3(x, 0.60f, z), Quaternion.Euler(0f, z > 0 ? 180f : 0f, 0f), "bangku:" + idx));
            r.PosisiBangkuPeron.Add(new Vector3(x, 0.55f, z));
            idx++;
        }
    }

    static GameObject BuatBangku(Transform induk, Vector3 pos, Quaternion rot)
    {
        var bangku = new GameObject("Bangku122");
        bangku.transform.SetParent(induk, false);
        bangku.transform.localPosition = pos;
        bangku.transform.localRotation = rot;
        var b = bangku.transform;
        var kayu = Mat("KayuBangku", new Color(0.45f, 0.32f, 0.2f), 0f, 0.5f);
        var besi = Mat("BesiBangku", new Color(0.2f, 0.22f, 0.25f), 0.5f, 0.5f);
        var dudukan = Kotak(b, "DudukanBangku", new Vector3(0f, 0.45f, 0f), new Vector3(1.8f, 0.07f, 0.45f), kayu, collider: true);
        Kotak(b, "SandaranBangku", new Vector3(0f, 0.78f, -0.22f), new Vector3(1.8f, 0.4f, 0.05f), kayu);
        Kotak(b, "KakiBangkuA", new Vector3(-0.8f, 0.22f, 0f), new Vector3(0.07f, 0.45f, 0.4f), besi);
        Kotak(b, "KakiBangkuB", new Vector3(0.8f, 0.22f, 0f), new Vector3(0.07f, 0.45f, 0.4f), besi);
        return dudukan;
    }

    static void BangunKotoran(RefDunia122 r, Transform akar)
    {
        var posisi = new[]
        {
            new Vector3(5.8f, 0.03f, -3.2f), new Vector3(-5.4f, 0.03f, 4.2f),
            new Vector3(3.0f, 0.03f, 8.8f), new Vector3(-3.2f, 0.03f, -8.6f),
            new Vector3(9.9f, 0.03f, -8.9f), new Vector3(155f, 0.57f, 3.2f),
        };
        var noda = Mat("NodaKotoran", new Color(0.16f, 0.13f, 0.10f), 0f, 0.2f);
        var sampah = Mat("SampahKotoran", new Color(0.75f, 0.72f, 0.68f), 0f, 0.5f);
        var daun = Mat("DaunKering", new Color(0.55f, 0.4f, 0.18f), 0f, 0.4f);
        for (int i = 0; i < posisi.Length; i++)
        {
            var kotoran = new GameObject("Kotoran" + i);
            kotoran.transform.SetParent(akar, false);
            kotoran.transform.localPosition = posisi[i];
            var k = kotoran.transform;
            var dasar = Silinder(k, "Noda", new Vector3(0f, 0.01f, 0f), 0.45f, 0.02f, noda);
            var col = dasar.AddComponent<BoxCollider>();
            col.size = new Vector3(1f, 0.4f, 1f);
            col.center = new Vector3(0f, 0.15f, 0f);
            Kotak(k, "SampahA", new Vector3(0.2f, 0.05f, 0.1f), new Vector3(0.22f, 0.08f, 0.16f), sampah);
            Kotak(k, "SampahB", new Vector3(-0.18f, 0.04f, -0.12f), new Vector3(0.16f, 0.06f, 0.2f), sampah);
            Kotak(k, "DaunA", new Vector3(0.05f, 0.03f, -0.25f), new Vector3(0.3f, 0.02f, 0.18f), daun);
            Kotak(k, "DaunB", new Vector3(-0.25f, 0.03f, 0.2f), new Vector3(0.24f, 0.02f, 0.15f), daun);
            string id = "kotoran:" + i;
            TambahInteraksi(r, dasar, id, 2.6f);
            r.Kotoran.Add((kotoran, id));
        }
    }
}
