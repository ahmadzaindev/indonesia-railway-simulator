// BangunKereta122.cs — Membangun rangkaian Babaranjang (CC205 + gerbong batu bara),
// KRL Commuter Line, dan kereta parkir di emplasemen Stasiun Zain (runtime, low-poly).
// CC201 memakai rangkaian yang sudah ada di scene (diambil alih dari TrainController lama).
using System.Collections.Generic;
using UnityEngine;

public static class BangunKereta122
{
    static readonly Dictionary<string, Material> Bahan = new Dictionary<string, Material>();
    static readonly HashSet<int> jalurParkir = new HashSet<int>();
    public static RangkaianKereta LokoLangsir { get; private set; }

    public static bool JalurTerisiParkir(int jalur) => jalurParkir.Contains(jalur);

    static Material Mat(string nama, Color warna, float metalik = 0f, float halus = 0.35f, float emisi = 0f)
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

    static GameObject Kotak(Transform induk, string nama, Vector3 pos, Vector3 ukuran, Material bahan, float rotY = 0f)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nama;
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localScale = ukuran;
        go.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        go.GetComponent<MeshRenderer>().sharedMaterial = bahan;
        Object.Destroy(go.GetComponent<BoxCollider>());
        return go;
    }

    static GameObject Silinder(Transform induk, string nama, Vector3 pos, float radius, float tinggi, Material bahan)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = nama;
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localScale = new Vector3(radius * 2f, tinggi / 2f, radius * 2f);
        go.GetComponent<MeshRenderer>().sharedMaterial = bahan;
        Object.Destroy(go.GetComponent<CapsuleCollider>());
        return go;
    }

    static void Bogie(Transform gerbong, float x, int gandar, List<Transform> roda, List<float> offsetRoda, float offsetPusatGerbong)
    {
        var bogie = new GameObject("Bogie");
        bogie.transform.SetParent(gerbong, false);
        bogie.transform.localPosition = new Vector3(x, 0f, 0f);
        float bentang = gandar == 3 ? 3.4f : 2.4f;
        Kotak(bogie.transform, "RangkaBogie", new Vector3(0f, 0.78f, 0f), new Vector3(bentang, 0.28f, 2.0f), Mat("Hitam", new Color(0.05f, 0.05f, 0.06f)));
        for (int i = 0; i < gandar; i++)
        {
            float gx = gandar == 1 ? 0f : -bentang / 2f + 0.4f + i * (bentang - 0.8f) / (gandar - 1);
            foreach (float z in new[] { -0.5335f, 0.5335f })
            {
                var poros = new GameObject("PorosRoda");
                poros.transform.SetParent(bogie.transform, false);
                poros.transform.localPosition = new Vector3(gx, 0.86f, z);
                var rodaGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                rodaGo.name = "Roda";
                rodaGo.transform.SetParent(poros.transform, false);
                rodaGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                rodaGo.transform.localScale = new Vector3(0.84f, 0.06f, 0.84f);
                rodaGo.GetComponent<MeshRenderer>().sharedMaterial = Mat("RodaBaja", new Color(0.35f, 0.36f, 0.38f), 0.85f, 0.6f);
                Object.Destroy(rodaGo.GetComponent<CapsuleCollider>());
                roda.Add(poros.transform);
                offsetRoda.Add(offsetPusatGerbong - (x + gx));
            }
            var asRoda = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            asRoda.name = "AsRoda";
            asRoda.transform.SetParent(bogie.transform, false);
            asRoda.transform.localPosition = new Vector3(gx, 0.86f, 0f);
            asRoda.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            asRoda.transform.localScale = new Vector3(0.14f, 0.75f, 0.14f);
            asRoda.GetComponent<MeshRenderer>().sharedMaterial = Mat("AbuGelap", new Color(0.16f, 0.17f, 0.19f));
            Object.Destroy(asRoda.GetComponent<CapsuleCollider>());
        }
    }

    static AudioSource Suara(Transform induk, string nama, AudioClip klip, float volume, bool loop = true)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        go.transform.localPosition = new Vector3(0f, 2f, 0f);
        var a = go.AddComponent<AudioSource>();
        a.clip = klip;
        a.loop = loop;
        a.volume = volume;
        a.spatialBlend = 0.5f;
        return a;
    }

    static Light SorotDepan(Transform gerbongDepan, float x)
    {
        var go = new GameObject("SorotDepan122");
        go.transform.SetParent(gerbongDepan, false);
        go.transform.localPosition = new Vector3(x, 2.6f, 0f);
        go.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        var sp = go.AddComponent<Light>();
        sp.type = LightType.Spot;
        sp.color = new Color(1f, 0.95f, 0.8f);
        sp.intensity = 1.2f;
        sp.range = 60f;
        sp.spotAngle = 26f;
        sp.shadows = LightShadows.None;
        var bola = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bola.name = "LampuSorotBola";
        bola.transform.SetParent(go.transform, false);
        bola.transform.localScale = Vector3.one * 0.3f;
        bola.GetComponent<MeshRenderer>().sharedMaterial = Mat("LampuSorot", new Color(1f, 0.95f, 0.75f), 0f, 0.5f, 2.4f);
        Object.Destroy(bola.GetComponent<SphereCollider>());
        return sp;
    }

    // ---------- CC201 dari scene ----------
    public static RangkaianKereta BangunCC201DariScene()
    {
        var lama = Object.FindFirstObjectByType<TrainController>();
        if (lama == null) return null;
        lama.enabled = false;
        var akarLama = lama.transform;

        var akar = new GameObject("RangkaianCC201");
        var r = new RangkaianKereta { Jenis = "CC201", Akar = akar, BerhentiStasiun = true, KecepatanJelajah = 15f };

        const float ujungDepan = 8.22f;
        var namaGerbong = new List<string> { "LokomotifCC201", "Gerbong1", "Gerbong2", "Gerbong3", "Gerbong4" };
        foreach (string nama in namaGerbong)
        {
            var anak = akarLama.Find(nama);
            if (anak == null) continue;
            float pusatLokal = anak.localPosition.x;
            r.OffsetPusat.Add(ujungDepan - pusatLokal);
            anak.SetParent(akar.transform, false);
            anak.localPosition = Vector3.zero;
            anak.localRotation = Quaternion.identity;
            r.Gerbong.Add(anak);
            foreach (var poros in anak.GetComponentsInChildren<Transform>(true))
            {
                if (poros.gameObject.name != "PorosRoda") continue;
                // posisi poros relatif pusat gerbong (gerbong kini di origin lokal akar)
                float lokalX = poros.position.x - anak.position.x;
                r.Roda.Add(poros);
                r.OffsetRoda.Add((ujungDepan - pusatLokal) - lokalX);
            }
        }
        r.Panjang = 100f;
        r.SumberKlakson = lama.sumberKlakson;
        r.SumberDeru = lama.sumberDeru;
        if (r.SumberDeru != null) r.SumberDeru.transform.SetParent(r.Gerbong[0], false);
        if (r.SumberKlakson != null) r.SumberKlakson.transform.SetParent(r.Gerbong[0], false);
        r.SumberMesin = Suara(r.Gerbong[0], "MesinCC201", AudioSynth.DieselBerat(), 0.4f);
        r.SumberMesin.pitch = 1.18f;
        r.LampuSorot = r.Gerbong[0].GetComponentInChildren<Light>(true);
        akarLama.gameObject.SetActive(false);
        return r;
    }

    // ---------- Babaranjang: 2× CC205 + 20 gerbong batu bara ----------
    static Transform BuatCC205(Transform akar, float offsetPusat, RangkaianKereta r, bool depan)
    {
        var loko = new GameObject(depan ? "CC205Depan" : "CC205Belakang");
        loko.transform.SetParent(akar, false);
        var t = loko.transform;
        var biru = Mat("BiruCC205", new Color(0.07f, 0.18f, 0.42f), 0.25f, 0.5f);
        var putih = Mat("PutihKereta", new Color(0.92f, 0.93f, 0.95f), 0.1f, 0.45f);
        var hitam = Mat("Hitam", new Color(0.05f, 0.05f, 0.06f));
        var abu = Mat("AbuGelap", new Color(0.16f, 0.17f, 0.19f));
        var kaca = Mat("KacaKereta", new Color(0.08f, 0.12f, 0.18f), 0.6f, 0.85f);

        Kotak(t, "Rangka", new Vector3(0f, 1.15f, 0f), new Vector3(19.6f, 0.3f, 2.9f), hitam);
        Kotak(t, "KapPanjang", new Vector3(-3.2f, 2.35f, 0f), new Vector3(11.5f, 2.1f, 2.5f), biru);
        Kotak(t, "GarisPutihKap", new Vector3(-3.2f, 2.9f, 1.26f), new Vector3(11.5f, 0.3f, 0.02f), putih);
        Kotak(t, "GarisPutihKap2", new Vector3(-3.2f, 2.9f, -1.26f), new Vector3(11.5f, 0.3f, 0.02f), putih);
        Kotak(t, "Radiator", new Vector3(-7.6f, 2.3f, 1.26f), new Vector3(2.6f, 1.4f, 0.03f), abu);
        Kotak(t, "Radiator2", new Vector3(-7.6f, 2.3f, -1.26f), new Vector3(2.6f, 1.4f, 0.03f), abu);
        Kotak(t, "Kabin", new Vector3(4.6f, 2.65f, 0f), new Vector3(2.8f, 2.7f, 2.9f), biru);
        Kotak(t, "KacaKabinDepan", new Vector3(6.02f, 3.3f, 0f), new Vector3(0.03f, 0.8f, 2.2f), kaca);
        Kotak(t, "KacaKabinSamping", new Vector3(4.6f, 3.3f, 1.46f), new Vector3(2.0f, 0.8f, 0.03f), kaca);
        Kotak(t, "KacaKabinSamping2", new Vector3(4.6f, 3.3f, -1.46f), new Vector3(2.0f, 0.8f, 0.03f), kaca);
        Kotak(t, "AtapKabin", new Vector3(4.6f, 4.06f, 0f), new Vector3(3.0f, 0.12f, 3.0f), abu);
        Kotak(t, "KapPendek", new Vector3(7.9f, 2.05f, 0f), new Vector3(3.6f, 1.7f, 2.5f), biru);
        Kotak(t, "GarisMerahDepan", new Vector3(9.72f, 2.0f, 0f), new Vector3(0.03f, 0.7f, 1.6f), Mat("MerahKAI", new Color(0.78f, 0.10f, 0.12f)));
        Kotak(t, "Tangki", new Vector3(0f, 0.62f, 0f), new Vector3(6.5f, 0.55f, 2.2f), hitam);
        Silinder(t, "Knalpot", new Vector3(-2f, 3.55f, 0f), 0.16f, 0.3f, hitam);
        Silinder(t, "Kipas", new Vector3(-5f, 3.46f, 0f), 0.6f, 0.08f, abu);
        TeksSederhana(t, "TeksCC205", "CC 205", new Vector3(4.6f, 2.2f, 1.47f), 0.5f, Color.white, 180f);
        TeksSederhana(t, "TeksCC205B", "CC 205", new Vector3(4.6f, 2.2f, -1.47f), 0.5f, Color.white, 0f);
        Bogie(t, 6.6f, 3, r.Roda, r.OffsetRoda, offsetPusat);
        Bogie(t, -6.6f, 3, r.Roda, r.OffsetRoda, offsetPusat);
        return t;
    }

    static Transform BuatGerbongBatuBara(Transform akar, float offsetPusat, RangkaianKereta r, int nomor)
    {
        var g = new GameObject("GerbongBatuBara" + nomor);
        g.transform.SetParent(akar, false);
        var t = g.transform;
        var badan = Mat("BadanHopper", new Color(0.23f, 0.20f, 0.18f), 0.35f, 0.55f);
        var batu = Mat("BatuBara", new Color(0.03f, 0.03f, 0.035f), 0.1f, 0.25f);
        var hitam = Mat("Hitam", new Color(0.05f, 0.05f, 0.06f));
        Kotak(t, "Rangka", new Vector3(0f, 1.05f, 0f), new Vector3(13.6f, 0.25f, 2.7f), hitam);
        // dinding hopper terbuka
        Kotak(t, "DindingKiri", new Vector3(0f, 2.15f, 1.32f), new Vector3(13.2f, 2.0f, 0.08f), badan);
        Kotak(t, "DindingKanan", new Vector3(0f, 2.15f, -1.32f), new Vector3(13.2f, 2.0f, 0.08f), badan);
        Kotak(t, "DindingDepan", new Vector3(6.6f, 2.15f, 0f), new Vector3(0.08f, 2.0f, 2.6f), badan);
        Kotak(t, "DindingBelakang", new Vector3(-6.6f, 2.15f, 0f), new Vector3(0.08f, 2.0f, 2.6f), badan);
        for (int i = 0; i < 7; i++)
        {
            float x = -5.7f + i * 1.9f;
            Kotak(t, "RusukKiri" + i, new Vector3(x, 2.15f, 1.38f), new Vector3(0.14f, 2.0f, 0.06f), badan);
            Kotak(t, "RusukKanan" + i, new Vector3(x, 2.15f, -1.38f), new Vector3(0.14f, 2.0f, 0.06f), badan);
        }
        // muatan batu bara: gundukan hitam
        Kotak(t, "MuatanBatuBara", new Vector3(0f, 3.05f, 0f), new Vector3(12.6f, 0.35f, 2.3f), batu);
        Kotak(t, "Gundukan1", new Vector3(-3f, 3.28f, 0f), new Vector3(4.5f, 0.3f, 1.9f), batu);
        Kotak(t, "Gundukan2", new Vector3(2.5f, 3.3f, 0.2f), new Vector3(5f, 0.34f, 1.8f), batu);
        TeksSederhana(t, "TeksBabaranjang", "BABARANJANG", new Vector3(0f, 2.3f, 1.37f), 0.42f, new Color(0.95f, 0.8f, 0.3f), 180f);
        TeksSederhana(t, "TeksBabaranjangB", "BABARANJANG", new Vector3(0f, 2.3f, -1.37f), 0.42f, new Color(0.95f, 0.8f, 0.3f), 0f);
        Bogie(t, 4.9f, 2, r.Roda, r.OffsetRoda, offsetPusat);
        Bogie(t, -4.9f, 2, r.Roda, r.OffsetRoda, offsetPusat);
        return t;
    }

    public static RangkaianKereta BangunBabaranjang()
    {
        var akar = new GameObject("RangkaianBabaranjang");
        var r = new RangkaianKereta
        {
            Jenis = "Babaranjang",
            Akar = akar,
            BerhentiStasiun = false,
            KecepatanJelajah = 9.5f,
            Akselerasi = 0.30f,
            Deselerasi = 0.50f,
        };
        float offset = 10.1f; // pusat loko depan (panjang loko ±19,8 + coupler)
        r.Gerbong.Add(BuatCC205(akar.transform, offset, r, true));
        r.OffsetPusat.Add(offset);
        offset += 20.6f;
        r.Gerbong.Add(BuatCC205(akar.transform, offset, r, false));
        r.OffsetPusat.Add(offset);
        for (int i = 0; i < 20; i++)
        {
            offset += i == 0 ? 17.6f : 14.6f;
            r.Gerbong.Add(BuatGerbongBatuBara(akar.transform, offset, r, i + 1));
            r.OffsetPusat.Add(offset);
        }
        r.Panjang = offset + 7.3f;
        r.SumberMesin = Suara(r.Gerbong[0], "MesinCC205", AudioSynth.DieselBerat(), 0.6f);
        r.SumberKlakson = Suara(r.Gerbong[0], "KlaksonCC205", AudioSynth.Klakson(), 0.9f, false);
        r.SumberDeru = Suara(r.Gerbong[1], "DeruBabaranjang", AudioSynth.DeruKereta(), 0.6f);
        r.SumberDeru.pitch = 0.8f;
        r.LampuSorot = SorotDepan(r.Gerbong[0], 9.85f);
        return r;
    }

    // ---------- KRL Commuter Line: 8 gerbong stainless garis merah ----------
    static Transform BuatGerbongKRL(Transform akar, float offsetPusat, RangkaianKereta r, int nomor, bool ujungDepan, bool ujungBelakang)
    {
        var g = new GameObject("GerbongKRL" + nomor);
        g.transform.SetParent(akar, false);
        var t = g.transform;
        var baja = Mat("StainlessKRL", new Color(0.78f, 0.80f, 0.83f), 0.85f, 0.55f);
        var merah = Mat("MerahKAI", new Color(0.78f, 0.10f, 0.12f), 0.2f, 0.5f);
        var kaca = Mat("KacaKereta", new Color(0.08f, 0.12f, 0.18f), 0.6f, 0.85f);
        var hitam = Mat("Hitam", new Color(0.05f, 0.05f, 0.06f));
        var abu = Mat("AbuGelap", new Color(0.16f, 0.17f, 0.19f));

        Kotak(t, "Badan", new Vector3(0f, 2.3f, 0f), new Vector3(19.8f, 2.55f, 2.9f), baja);
        Kotak(t, "PitaJendela", new Vector3(0f, 2.9f, 0f), new Vector3(19.0f, 0.8f, 2.94f), kaca);
        Kotak(t, "GarisMerah", new Vector3(0f, 2.05f, 1.46f), new Vector3(19.4f, 0.34f, 0.02f), merah);
        Kotak(t, "GarisMerah2", new Vector3(0f, 2.05f, -1.46f), new Vector3(19.4f, 0.34f, 0.02f), merah);
        Kotak(t, "Atap", new Vector3(0f, 3.66f, 0f), new Vector3(19.4f, 0.16f, 2.7f), abu);
        Kotak(t, "RangkaBawah", new Vector3(0f, 0.95f, 0f), new Vector3(19.4f, 0.3f, 2.6f), hitam);
        // pintu geser (4 per sisi)
        foreach (float x in new[] { -7.4f, -2.5f, 2.5f, 7.4f })
        {
            Kotak(t, "PintuKRL", new Vector3(x, 2.0f, 1.46f), new Vector3(1.3f, 1.95f, 0.03f), abu);
            Kotak(t, "PintuKRL2", new Vector3(x, 2.0f, -1.46f), new Vector3(1.3f, 1.95f, 0.03f), abu);
        }
        if (ujungDepan)
        {
            Kotak(t, "MukaDepan", new Vector3(9.92f, 2.3f, 0f), new Vector3(0.06f, 2.55f, 2.9f), merah);
            Kotak(t, "KacaDepan", new Vector3(9.96f, 3.0f, 0f), new Vector3(0.03f, 0.7f, 2.2f), kaca);
        }
        if (ujungBelakang)
        {
            Kotak(t, "MukaBelakang", new Vector3(-9.92f, 2.3f, 0f), new Vector3(0.06f, 2.55f, 2.9f), merah);
            Kotak(t, "KacaBelakang", new Vector3(-9.96f, 3.0f, 0f), new Vector3(0.03f, 0.7f, 2.2f), kaca);
        }
        // pantograf di gerbong genap
        if (nomor % 2 == 0)
        {
            var panto = new GameObject("Pantograf");
            panto.transform.SetParent(t, false);
            panto.transform.localPosition = new Vector3(0f, 3.74f, 0f);
            Kotak(panto.transform, "KakiPantoA", new Vector3(-0.7f, 0.35f, 0f), new Vector3(0.06f, 0.8f, 0.06f), hitam, 0f).transform.localRotation = Quaternion.Euler(0f, 0f, 32f);
            Kotak(panto.transform, "KakiPantoB", new Vector3(0.7f, 0.35f, 0f), new Vector3(0.06f, 0.8f, 0.06f), hitam, 0f).transform.localRotation = Quaternion.Euler(0f, 0f, -32f);
            Kotak(panto.transform, "KontakPanto", new Vector3(0f, 0.78f, 0f), new Vector3(1.7f, 0.05f, 0.3f), abu);
        }
        TeksSederhana(t, "TeksCommuter", "COMMUTER LINE", new Vector3(0f, 1.62f, 1.47f), 0.34f, merah.color, 180f);
        TeksSederhana(t, "TeksCommuterB", "COMMUTER LINE", new Vector3(0f, 1.62f, -1.47f), 0.34f, merah.color, 0f);
        Bogie(t, 7.2f, 2, r.Roda, r.OffsetRoda, offsetPusat);
        Bogie(t, -7.2f, 2, r.Roda, r.OffsetRoda, offsetPusat);
        return t;
    }

    public static RangkaianKereta BangunKRL(string nama)
    {
        var akar = new GameObject("RangkaianKRL");
        var r = new RangkaianKereta
        {
            Jenis = "KRL",
            Akar = akar,
            BerhentiStasiun = true,
            KecepatanJelajah = 17f,
            Akselerasi = 0.8f,
            Deselerasi = 1.0f,
        };
        float offset = 10.1f;
        for (int i = 0; i < 8; i++)
        {
            r.Gerbong.Add(BuatGerbongKRL(akar.transform, offset, r, i + 1, i == 0, i == 7));
            r.OffsetPusat.Add(offset);
            offset += 20.6f;
        }
        r.Panjang = offset - 20.6f + 10.1f;
        r.SumberMesin = Suara(r.Gerbong[0], "MotorKRL", AudioSynth.MotorListrik(), 0.4f);
        r.SumberKlakson = Suara(r.Gerbong[0], "KlaksonKRL", AudioSynth.KlaksonKRL(), 0.85f, false);
        r.SumberDeru = Suara(r.Gerbong[3], "DeruKRL", AudioSynth.DeruKereta(), 0.45f);
        r.SumberDeru.pitch = 1.25f;
        r.LampuSorot = SorotDepan(r.Gerbong[0], 10.05f);
        return r;
    }

    // ---------- Kereta parkir di emplasemen ----------
    public static void BangunKeretaParkir()
    {
        // KRL parkir di Jalur 7
        jalurParkir.Add(7);
        var krlParkir = BangunKRL("KRL Parkir");
        krlParkir.Akar.name = "KRLParkirJalur7";
        var jalur7 = new JalurPath(JadwalKereta122.ZJalur(7));
        krlParkir.TerapkanPosisi(jalur7, jalur7.SUntukX(188f), 1);
        // gerbong cadangan di Jalur 2
        jalurParkir.Add(2);
        var cadangan = new RangkaianKereta { Jenis = "Cadangan" };
        var akarCadangan = new GameObject("GerbongCadanganJalur2");
        cadangan.Akar = akarCadangan;
        float offset = 10f;
        for (int i = 0; i < 3; i++)
        {
            cadangan.Gerbong.Add(BuatGerbongBatuBara(akarCadangan.transform, offset, cadangan, 90 + i));
            cadangan.OffsetPusat.Add(offset);
            offset += 14.6f;
        }
        cadangan.Panjang = offset;
        var jalur2 = new JalurPath(JadwalKereta122.ZJalur(2));
        cadangan.TerapkanPosisi(jalur2, jalur2.SUntukX(180f), 1);
        // lokomotif CC205 cadangan di Jalur 9
        jalurParkir.Add(9);
        var lokoCadangan = new RangkaianKereta { Jenis = "CC205Cadangan" };
        var akarLoko = new GameObject("CC205CadanganJalur9");
        lokoCadangan.Akar = akarLoko;
        lokoCadangan.Gerbong.Add(BuatCC205(akarLoko.transform, 10.1f, lokoCadangan, true));
        lokoCadangan.OffsetPusat.Add(10.1f);
        lokoCadangan.Panjang = 20.2f;
        var jalur9 = new JalurPath(JadwalKereta122.ZJalur(9));
        lokoCadangan.TerapkanPosisi(jalur9, jalur9.SUntukX(185f), 1);
        LokoLangsir = lokoCadangan;
    }

    static void TeksSederhana(Transform induk, string nama, string isi, Vector3 pos, float ukuran, Color warna, float rotY)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        var tm = go.AddComponent<TextMesh>();
        tm.text = isi;
        tm.fontSize = 64;
        tm.characterSize = ukuran * 0.16f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = warna;
        var mr = go.GetComponent<MeshRenderer>();
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }
}
