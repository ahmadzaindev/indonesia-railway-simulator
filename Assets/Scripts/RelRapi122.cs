// RelRapi122.cs — Rel rapi seperti sungguhan 1.2.2: balas trapesium bahu miring bersih,
// bantalan beton seragam sejajar, penambat di tiap bantalan, rel baja berprofil dengan
// permukaan kepala mengkilap bekas roda. Semua digabung jadi sedikit mesh (ringan di vivo Y05).
using System.Collections.Generic;
using UnityEngine;

public static class RelRapi122
{
    public const float TinggiKepalaRel = 0.44f;
    public const float SetengahLebarRel = 0.5335f;

    static readonly Dictionary<string, Material> Bahan = new Dictionary<string, Material>();

    public static Material Mat(string nama, Color warna, float metalik, float halus)
    {
        if (Bahan.TryGetValue(nama, out var m)) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.color = warna;
        m.SetFloat("_Metallic", metalik);
        m.SetFloat("_Smoothness", halus);
        Bahan[nama] = m;
        return m;
    }

    public static Material BahanBalas => Mat("BalasRapi", new Color(0.42f, 0.39f, 0.35f), 0f, 0.15f);
    public static Material BahanBantalan => Mat("BantalanBetonRapi", new Color(0.62f, 0.63f, 0.65f), 0f, 0.3f);
    public static Material BahanRel => Mat("RelBajaRapi", new Color(0.45f, 0.47f, 0.50f), 0.9f, 0.35f);
    public static Material BahanKepalaRel => Mat("KepalaRelMengkilap", new Color(0.85f, 0.88f, 0.92f), 1f, 0.92f);
    public static Material BahanPenambat => Mat("PenambatRapi", new Color(0.10f, 0.10f, 0.11f), 0.4f, 0.4f);

    // Gabungkan banyak kotak (posisi, rotasi Y derajat, skala) jadi satu mesh.
    public static GameObject GabungKotak(Transform induk, string nama,
        List<(Vector3 pos, float rotY, Vector3 skala)> kotak, Material bahan, bool collider = false)
    {
        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var tris = new List<int>();
        var uvs = new List<Vector2>();
        Vector3[] sudut =
        {
            new Vector3(-0.5f, -0.5f, -0.5f), new Vector3(0.5f, -0.5f, -0.5f),
            new Vector3(0.5f, 0.5f, -0.5f), new Vector3(-0.5f, 0.5f, -0.5f),
            new Vector3(-0.5f, -0.5f, 0.5f), new Vector3(0.5f, -0.5f, 0.5f),
            new Vector3(0.5f, 0.5f, 0.5f), new Vector3(-0.5f, 0.5f, 0.5f),
        };
        int[][] sisi =
        {
            new[] { 0, 1, 2, 3 }, new[] { 5, 4, 7, 6 }, new[] { 4, 0, 3, 7 },
            new[] { 1, 5, 6, 2 }, new[] { 3, 2, 6, 7 }, new[] { 4, 5, 1, 0 },
        };
        Vector3[] normalSisi =
        {
            Vector3.back, Vector3.forward, Vector3.left, Vector3.right, Vector3.up, Vector3.down,
        };
        foreach (var (pos, rotY, skala) in kotak)
        {
            var rot = Quaternion.Euler(0f, rotY, 0f);
            for (int s = 0; s < 6; s++)
            {
                int dasar = verts.Count;
                foreach (int idx in sisi[s])
                {
                    var lokal = Vector3.Scale(sudut[idx], skala);
                    verts.Add(pos + rot * lokal);
                    norms.Add(rot * normalSisi[s]);
                    uvs.Add(new Vector2(sudut[idx].x + 0.5f, sudut[idx].y + 0.5f));
                }
                tris.Add(dasar); tris.Add(dasar + 1); tris.Add(dasar + 2);
                tris.Add(dasar); tris.Add(dasar + 2); tris.Add(dasar + 3);
            }
        }
        var mesh = new Mesh { name = nama };
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = bahan;
        if (collider) go.AddComponent<MeshCollider>();
        return go;
    }

    // Balas trapesium: lebar bawah 5,8 — lebar atas 3,7 — tinggi 0,20 (atas y=0,20).
    public static GameObject BalasTrapesium(Transform induk, string nama, float x0, float x1, float z)
    {
        float y0 = 0f, y1 = 0.20f;
        float bBawah = 2.9f, bAtas = 1.85f;
        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var tris = new List<int>();
        var uvs = new List<Vector2>();
        void Kuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int dasar = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c); verts.Add(d);
            var n = Vector3.Cross(b - a, d - a).normalized;
            for (int i = 0; i < 4; i++) { norms.Add(n); uvs.Add(new Vector2(i % 2, i / 2)); }
            tris.Add(dasar); tris.Add(dasar + 1); tris.Add(dasar + 2);
            tris.Add(dasar); tris.Add(dasar + 2); tris.Add(dasar + 3);
        }
        // atas
        Kuad(new Vector3(x0, y1, z - bAtas), new Vector3(x1, y1, z - bAtas), new Vector3(x1, y1, z + bAtas), new Vector3(x0, y1, z + bAtas));
        // bahu miring kiri/kanan
        Kuad(new Vector3(x0, y0, z - bBawah), new Vector3(x1, y0, z - bBawah), new Vector3(x1, y1, z - bAtas), new Vector3(x0, y1, z - bAtas));
        Kuad(new Vector3(x0, y1, z + bAtas), new Vector3(x1, y1, z + bAtas), new Vector3(x1, y0, z + bBawah), new Vector3(x0, y0, z + bBawah));
        // ujung
        Kuad(new Vector3(x0, y0, z - bBawah), new Vector3(x0, y1, z - bAtas), new Vector3(x0, y1, z + bAtas), new Vector3(x0, y0, z + bBawah));
        Kuad(new Vector3(x1, y0, z + bBawah), new Vector3(x1, y1, z + bAtas), new Vector3(x1, y1, z - bAtas), new Vector3(x1, y0, z - bBawah));
        var mesh = new Mesh { name = nama };
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = BahanBalas;
        go.AddComponent<MeshCollider>();
        return go;
    }

    static void TambahBantalanDanPenambat(List<(Vector3, float, Vector3)> bantalan,
        List<(Vector3, float, Vector3)> penambat, Vector3 pusat, float rotY)
    {
        bantalan.Add((pusat, rotY, new Vector3(0.24f, 0.12f, 2.4f)));
        var rot = Quaternion.Euler(0f, rotY, 0f);
        foreach (float dz in new[] { -0.62f, -0.45f, 0.45f, 0.62f })
        {
            var p = pusat + rot * new Vector3(0f, 0.075f, dz);
            penambat.Add((p, rotY, new Vector3(0.10f, 0.035f, 0.09f)));
        }
    }

    static void TambahRelLurus(List<(Vector3, float, Vector3)> rel, List<(Vector3, float, Vector3)> kepala,
        float x0, float x1, float z)
    {
        float panjang = x1 - x0;
        float pusatX = (x0 + x1) / 2f;
        foreach (float dz in new[] { -SetengahLebarRel, SetengahLebarRel })
        {
            rel.Add((new Vector3(pusatX, 0.335f, z + dz), 0f, new Vector3(panjang, 0.03f, 0.14f)));   // kaki rel
            rel.Add((new Vector3(pusatX, 0.39f, z + dz), 0f, new Vector3(panjang, 0.08f, 0.07f)));    // badan rel
            kepala.Add((new Vector3(pusatX, TinggiKepalaRel - 0.005f, z + dz), 0f, new Vector3(panjang, 0.01f, 0.05f))); // kepala mengkilap
        }
    }

    // Satu jalur lurus rapi dari x0..x1 pada z (bantalan seragam 0,65 m).
    public static void BangunJalurLurus(Transform induk, string nama, float x0, float x1, float z, bool balas = true)
    {
        if (balas) BalasTrapesium(induk, nama + "Balas", x0, x1, z);
        var bantalan = new List<(Vector3, float, Vector3)>();
        var penambat = new List<(Vector3, float, Vector3)>();
        for (float x = x0 + 0.4f; x <= x1 - 0.2f; x += 0.65f)
            TambahBantalanDanPenambat(bantalan, penambat, new Vector3(x, 0.26f, z), 0f);
        GabungKotak(induk, nama + "Bantalan", bantalan, BahanBantalan);
        GabungKotak(induk, nama + "Penambat", penambat, BahanPenambat);
        var rel = new List<(Vector3, float, Vector3)>();
        var kepala = new List<(Vector3, float, Vector3)>();
        TambahRelLurus(rel, kepala, x0, x1, z);
        GabungKotak(induk, nama + "Rel", rel, BahanRel);
        GabungKotak(induk, nama + "KepalaRel", kepala, BahanKepalaRel);
    }

    // Jalur wesel melengkung mengikuti profil z(x) dari jalur utama ke jalur tujuan.
    public static void BangunJalurWesel(Transform induk, string nama, float zTujuan)
    {
        var bantalan = new List<(Vector3, float, Vector3)>();
        var penambat = new List<(Vector3, float, Vector3)>();
        var rel = new List<(Vector3, float, Vector3)>();
        var kepala = new List<(Vector3, float, Vector3)>();
        const float x0 = 96f, x1 = 136f;
        for (float x = x0 + 0.4f; x <= x1; x += 0.65f)
        {
            float z = JalurPath.ProfilZ(x, zTujuan);
            float z2 = JalurPath.ProfilZ(x + 1f, zTujuan);
            float rotY = Mathf.Atan2(z2 - z, 1f) * Mathf.Rad2Deg;
            TambahBantalanDanPenambat(bantalan, penambat, new Vector3(x, 0.26f, z), -rotY);
        }
        for (float x = x0; x < x1; x += 2f)
        {
            float z = JalurPath.ProfilZ(x + 1f, zTujuan);
            float z2 = JalurPath.ProfilZ(x + 2f, zTujuan);
            float rotY = -Mathf.Atan2(z2 - z, 1f) * Mathf.Rad2Deg;
            float panjangSeg = Mathf.Sqrt(1f + (z2 - z) * (z2 - z)) * 2f + 0.05f;
            var rot = Quaternion.Euler(0f, rotY, 0f);
            foreach (float dz in new[] { -SetengahLebarRel, SetengahLebarRel })
            {
                var pusat = new Vector3(x + 1f, 0f, z) + rot * new Vector3(0f, 0f, dz);
                rel.Add((new Vector3(pusat.x, 0.335f, pusat.z), rotY, new Vector3(panjangSeg, 0.03f, 0.14f)));
                rel.Add((new Vector3(pusat.x, 0.39f, pusat.z), rotY, new Vector3(panjangSeg, 0.08f, 0.07f)));
                kepala.Add((new Vector3(pusat.x, TinggiKepalaRel - 0.005f, pusat.z), rotY, new Vector3(panjangSeg, 0.01f, 0.05f)));
            }
        }
        GabungKotak(induk, nama + "Bantalan", bantalan, BahanBantalan);
        GabungKotak(induk, nama + "Penambat", penambat, BahanPenambat);
        GabungKotak(induk, nama + "Rel", rel, BahanRel);
        GabungKotak(induk, nama + "KepalaRel", kepala, BahanKepalaRel);
    }

    // Wesel visual: lidah wesel + motor wesel di titik percabangan.
    public static void BangunWeselVisual(Transform induk, float x, float zTujuan)
    {
        var lidah = new List<(Vector3, float, Vector3)>();
        float arah = Mathf.Sign(zTujuan);
        lidah.Add((new Vector3(x + 2.2f, 0.40f, arah * 0.30f), -arah * 3.5f, new Vector3(4.6f, 0.05f, 0.05f)));
        lidah.Add((new Vector3(x + 2.2f, 0.40f, -arah * 0.30f), arah * 3.5f, new Vector3(4.6f, 0.05f, 0.05f)));
        GabungKotak(induk, "LidahWesel", lidah, BahanKepalaRel);
        var motor = new List<(Vector3, float, Vector3)>
        {
            (new Vector3(x, 0.42f, arah * 2.05f), 0f, new Vector3(0.9f, 0.5f, 0.55f)),
            (new Vector3(x + 0.4f, 0.30f, arah * 1.35f), 0f, new Vector3(0.08f, 0.06f, 1.4f)),
        };
        GabungKotak(induk, "MotorWesel", motor, Mat("MotorWeselAbu", new Color(0.35f, 0.37f, 0.40f), 0.3f, 0.4f));
    }
}
