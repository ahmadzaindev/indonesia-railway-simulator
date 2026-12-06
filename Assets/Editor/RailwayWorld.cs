// RailwayWorld.cs — Pembangun dunia perlintasan kereta Indonesia (prosedural, Tahap 1).
// Dipakai oleh RailwaySetup untuk scene Gameplay & MainMenu.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class RailwayWorld
{
    public const float LebarDunia = 400f;
    public const float ZRelSelatan = -2.3f;
    public const float ZRelUtara = 2.3f;
    public const float TinggiRelAtas = 0.44f;

    static readonly Dictionary<string, Material> Bahan = new Dictionary<string, Material>();
    static Font FontBawaan => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    // ---------- Tekstur & material ----------
    public static void BuatTeksturDanMaterial()
    {
        Directory.CreateDirectory("Assets/Textures");
        Directory.CreateDirectory("Assets/Textures/Photo");
        Directory.CreateDirectory("Assets/Materials");

        // --- Tahap 1.2 Photoreal Pass: tekstur FOTO PBR (generator gambar) + detail prosedural ---
        // Hero di-upscale ke 4096 dengan lapisan detail mikro multi-oktaf; pendukung 2048.
        var fotoAspal = BuatTeksturFotoPBR("AspalFoto", "FotoAspal", 4096, 0.30f, 101);
        var fotoBallast = BuatTeksturFotoPBR("BallastFoto", "FotoBallast", 4096, 0.42f, 102);
        var fotoRumput = BuatTeksturFotoPBR("RumputFoto", "FotoRumput", 2048, 0.30f, 103);
        var fotoDinding = BuatTeksturFotoPBR("DindingFoto", "FotoDinding", 4096, 0.22f, 104);
        var fotoGenteng = BuatTeksturFotoPBR("GentengFoto", "FotoGenteng", 4096, 0.45f, 105);
        var fotoBodi = BuatTeksturFotoPBR("BodiCC201Foto", "FotoBodiCC201", 4096, 0.28f, 106);
        var fotoTanah = BuatTeksturFotoPBR("TanahFoto", "FotoTanah", 2048, 0.38f, 107);
        var fotoDaun = BuatTeksturFotoPBR("DaunFoto", "FotoDaun", 2048, 0.35f, 108);

        // Cadangan prosedural (bila foto tidak ada) + material pendukung
        var pbrBeton = BuatTeksturPBR("BetonPBR", 1024, (x, y, rnd) =>
        {
            float noda = NoiseOktaf(x, y, 1024, 31);
            float v = 0.52f + (float)rnd.NextDouble() * 0.07f - noda * 0.14f;
            return (new Color(v, v, v * 0.97f), 0.3f + noda * 0.4f);
        }, 31);
        var pbrKayu = BuatTeksturPBR("KayuPBR", 1024, (x, y, rnd) =>
        {
            float serat = Mathf.Abs(Mathf.Sin(y * 0.22f + NoiseOktaf(x, y, 1024, 41) * 6f));
            float retak = HashSel(x / 64, y / 8, 42) < 0.06f ? 0.6f : 1f;
            return (new Color((0.30f + serat * 0.15f) * retak, (0.20f + serat * 0.09f) * retak, (0.12f + serat * 0.05f) * retak), serat * 0.6f);
        }, 41);

        Bahan["Aspal"] = BuatBahanPBR("Aspal", fotoAspal, 0.38f, 0f, new Vector2(1f, 57f));
        Bahan["Aspal"].color = new Color(0.52f, 0.53f, 0.56f);
        Bahan["Kerikil"] = BuatBahanPBR("Kerikil", fotoBallast, 0.12f, 0f, new Vector2(60f, 3.5f));
        Bahan["Rumput"] = BuatBahanPBR("Rumput", fotoRumput, 0.06f, 0f, new Vector2(55f, 55f));
        Bahan["Rumput"].color = new Color(0.70f, 0.80f, 0.64f);
        Bahan["TanahFoto"] = BuatBahanPBR("TanahFoto", fotoTanah, 0.08f, 0f, new Vector2(10f, 10f));
        Bahan["Beton"] = BuatBahanPBR("Beton", pbrBeton, 0.32f, 0f, new Vector2(3f, 3f));
        Bahan["Kayu"] = BuatBahanPBR("Kayu", pbrKayu, 0.22f, 0f, new Vector2(4f, 4f));
        Bahan["Genteng"] = BuatBahanPBR("Genteng", fotoGenteng, 0.34f, 0f, new Vector2(4f, 2f));
        Bahan["DindingPos"] = BuatBahanPBR("DindingPos", fotoDinding, 0.26f, 0f, new Vector2(1.6f, 1.2f));
        Bahan["DindingKrem"] = BuatBahanPBR("DindingKrem", fotoDinding, 0.26f, 0f, new Vector2(1.6f, 1.2f));
        Bahan["DindingKrem"].color = new Color(1.0f, 0.96f, 0.86f);
        Bahan["DindingBiru"] = BuatBahanPBR("DindingBiru", fotoDinding, 0.26f, 0f, new Vector2(1.6f, 1.2f));
        Bahan["DindingBiru"].color = new Color(0.72f, 0.82f, 0.95f);
        Bahan["DindingHijau"] = BuatBahanPBR("DindingHijau", fotoDinding, 0.26f, 0f, new Vector2(1.6f, 1.2f));
        Bahan["DindingHijau"].color = new Color(0.78f, 0.90f, 0.74f);
        Bahan["DindingMerahMuda"] = BuatBahanPBR("DindingMerahMuda", fotoDinding, 0.26f, 0f, new Vector2(1.6f, 1.2f));
        Bahan["DindingMerahMuda"].color = new Color(0.97f, 0.84f, 0.78f);
        Bahan["BodiCC201"] = BuatBahanPBR("BodiCC201", fotoBodi, 0.52f, 0.18f, new Vector2(1.5f, 1f));
        Bahan["DaunFoto"] = BuatBahanPBR("DaunFoto", fotoDaun, 0.05f, 0f, new Vector2(2f, 2f));
        Bahan["DaunFoto"].color = new Color(0.62f, 0.72f, 0.60f);
        Bahan["RelBaja"] = BuatBahan("RelBaja", new Color(0.50f, 0.52f, 0.55f), 0.82f, 0.9f);
        Bahan["RelKepala"] = BuatBahan("RelKepala", new Color(0.94f, 0.96f, 0.98f), 0.99f, 1.0f);
        Bahan["RodaBaja"] = BuatBahan("RodaBaja", new Color(0.14f, 0.14f, 0.16f), 0.78f, 0.85f);
        Bahan["Bantalan"] = BuatBahanPBR("Bantalan", pbrKayu, 0.16f, 0f, new Vector2(1f, 1f));
        Bahan["BantalanBeton"] = BuatBahanPBR("BantalanBeton", pbrBeton, 0.30f, 0f, new Vector2(1f, 1f));
        Bahan["Putih"] = BuatBahan("Putih", new Color(0.94f, 0.94f, 0.92f), 0.42f, 0f);
        Bahan["Merah"] = BuatBahan("Merah", new Color(0.78f, 0.13f, 0.12f), 0.42f, 0f);
        Bahan["Hitam"] = BuatBahan("Hitam", new Color(0.07f, 0.07f, 0.08f), 0.32f, 0.2f);
        Bahan["AbuGelap"] = BuatBahan("AbuGelap", new Color(0.20f, 0.21f, 0.23f), 0.38f, 0.35f);
        Bahan["Kaca"] = BuatBahan("Kaca", new Color(0.08f, 0.13f, 0.20f), 0.96f, 0.05f);
        Bahan["Kaca"].SetFloat("_EnvironmentMap", 1f);
        Bahan["AtapPos"] = Bahan["Genteng"];
        Bahan["BiruKAI"] = BuatBahan("BiruKAI", new Color(0.07f, 0.28f, 0.60f), 0.52f, 0.1f);
        Bahan["MerahKAI"] = BuatBahan("MerahKAI", new Color(0.80f, 0.15f, 0.15f), 0.52f, 0.1f);
        Bahan["PerakGerbong"] = BuatBahan("PerakGerbong", new Color(0.76f, 0.78f, 0.81f), 0.68f, 0.55f);
        Bahan["BatangPohon"] = BuatBahanPBR("BatangPohon", pbrKayu, 0.08f, 0f, new Vector2(1f, 2f));
        Bahan["BatangPohon"].color = new Color(0.55f, 0.45f, 0.38f);
        Bahan["Daun1"] = BuatBahan("Daun1", new Color(0.14f, 0.30f, 0.12f), 0.05f, 0f);
        Bahan["Daun2"] = BuatBahan("Daun2", new Color(0.18f, 0.38f, 0.15f), 0.05f, 0f);
        Bahan["Daun3"] = BuatBahan("Daun3", new Color(0.24f, 0.44f, 0.18f), 0.05f, 0f);
        Bahan["Tanah"] = Bahan["TanahFoto"];
        Bahan["KuningRambu"] = BuatBahan("KuningRambu", new Color(0.92f, 0.72f, 0.10f), 0.42f, 0f);
        Bahan["Seragam"] = BuatBahan("Seragam", new Color(0.09f, 0.14f, 0.30f), 0.30f, 0f);
        Bahan["Rompi"] = BuatBahan("Rompi", new Color(0.92f, 0.42f, 0.07f), 0.34f, 0f);
        Bahan["PerakReflektif"] = BuatBahan("PerakReflektif", new Color(0.85f, 0.87f, 0.88f), 0.92f, 0.6f);
        Bahan["PerakReflektif"].EnableKeyword("_EMISSION");
        Bahan["PerakReflektif"].SetColor("_EmissionColor", new Color(0.18f, 0.18f, 0.18f));
        Bahan["Kulit"] = BuatBahan("Kulit", new Color(0.60f, 0.42f, 0.30f), 0.42f, 0f);
        Bahan["Sepatu"] = BuatBahan("Sepatu", new Color(0.10f, 0.09f, 0.09f), 0.55f, 0.05f);
        Bahan["Bukit"] = BuatBahanGunung();
        Bahan["LampuMerah"] = BuatBahan("LampuMerah", new Color(0.32f, 0.07f, 0.07f), 0.42f, 0f);
        Bahan["LampuMerah"].EnableKeyword("_EMISSION");
        Bahan["LampuMerah"].SetColor("_EmissionColor", new Color(0.12f, 0.02f, 0.02f));
        Bahan["ReflektorMerah"] = BuatBahan("ReflektorMerah", new Color(0.85f, 0.10f, 0.08f), 0.85f, 0.1f);
        Bahan["ReflektorMerah"].EnableKeyword("_EMISSION");
        Bahan["ReflektorMerah"].SetColor("_EmissionColor", new Color(0.35f, 0.03f, 0.02f));
        Bahan["LampuSorot"] = BuatBahan("LampuSorot", new Color(1f, 0.95f, 0.75f), 0.5f, 0f);
        Bahan["LampuSorot"].EnableKeyword("_EMISSION");
        Bahan["LampuSorot"].SetColor("_EmissionColor", new Color(2.4f, 2.1f, 1.2f));

        // Material alpha-cutout daun & bilah rumput + awan foto (Tahap 1.2)
        Bahan["DaunAlpha"] = BuatBahanAlpha("DaunAlpha", BuatTeksturDaunAlpha(512, 201), 0.42f);
        Bahan["RumputBilah"] = BuatBahanAlpha("RumputBilah", BuatTeksturBilahRumput(256, 202), 0.5f);
        Bahan["AwanFoto"] = BuatBahanAwan(BuatTeksturAwan(512, 203));
        Bahan["Awan"] = Bahan["AwanFoto"];

        AssetDatabase.SaveAssets();
        Debug.Log("[World] Tekstur & material 1.2 selesai: " + Bahan.Count + " material.");
    }

    static Texture2D BuatTeksturNoise(string nama, int ukuran, Color dasar, float variasi, int benih)
    {
        var tex = new Texture2D(ukuran, ukuran, TextureFormat.RGB24, true);
        var rnd = new System.Random(benih);
        var px = new Color[ukuran * ukuran];
        for (int y = 0; y < ukuran; y++)
        for (int x = 0; x < ukuran; x++)
        {
            float n = (float)rnd.NextDouble() * 2f - 1f;
            float blok = ((x / 8) + (y / 8) * 57 + benih) % 5 / 5f * 0.5f;
            float f = 1f + n * variasi + blok * variasi * 0.6f;
            px[y * ukuran + x] = new Color(
                Mathf.Clamp01(dasar.r * f), Mathf.Clamp01(dasar.g * f), Mathf.Clamp01(dasar.b * f));
        }
        tex.SetPixels(px);
        tex.Apply();
        string path = "Assets/Textures/" + nama + ".png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null)
        {
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.mipmapEnabled = true;
            imp.SetPlatformTextureSettings(new TextureImporterPlatformSettings
            {
                name = "Android", overridden = true, maxTextureSize = ukuran,
                format = TextureImporterFormat.ASTC_6x6
            });
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static float HashSel(int x, int y, int benih)
    {
        int h = x * 374761393 + y * 668265263 + benih * 974634211;
        h = (h ^ (h >> 13)) * 1274126177;
        return ((h ^ (h >> 16)) & 0xffff) / 65535f;
    }


    // Noise nilai multi-oktaf tileable (0..1) untuk detail mikro tekstur foto.
    static float NoiseOktaf(int x, int y, int ukuran, int benih)
    {
        float total = 0f, amp = 0.5f, norm = 0f;
        foreach (int sel in new[] { 4, 8, 16, 32, 64, 128 })
        {
            float fx = (float)x / ukuran * sel, fy = (float)y / ukuran * sel;
            int x0 = Mathf.FloorToInt(fx), y0 = Mathf.FloorToInt(fy);
            float tx = fx - x0, ty = fy - y0;
            tx = tx * tx * (3f - 2f * tx); ty = ty * ty * (3f - 2f * ty);
            float v00 = HashSel(((x0 % sel) + sel) % sel, ((y0 % sel) + sel) % sel, benih + sel);
            float v10 = HashSel(((x0 + 1) % sel + sel) % sel, ((y0 % sel) + sel) % sel, benih + sel);
            float v01 = HashSel(((x0 % sel) + sel) % sel, ((y0 + 1) % sel + sel) % sel, benih + sel);
            float v11 = HashSel(((x0 + 1) % sel + sel) % sel, ((y0 + 1) % sel + sel) % sel, benih + sel);
            total += Mathf.Lerp(Mathf.Lerp(v00, v10, tx), Mathf.Lerp(v01, v11, tx), ty) * amp;
            norm += amp; amp *= 0.55f;
        }
        return total / norm;
    }

    // Tekstur PBR dari foto generator gambar: resize, buat tileable (blend tepi), desaturasi natural,
    // tambah detail mikro multi-oktaf, turunkan normal dari luminansi+detail. Hero = 4096 (Ultra).
    static (Texture2D albedo, Texture2D normal) BuatTeksturFotoPBR(string nama, string namaSumber, int ukuran, float kekuatanDetail, int benih)
    {
        string pathSumber = "Assets/Textures/Photo/" + namaSumber + ".png";
        string pathAlbAda = "Assets/Textures/" + nama + ".png";
        string pathNrmAda = "Assets/Textures/" + nama + "_N.png";
        if (File.Exists(pathAlbAda) && File.Exists(pathNrmAda))
        {
            var albAda = AssetDatabase.LoadAssetAtPath<Texture2D>(pathAlbAda);
            var nrmAda = AssetDatabase.LoadAssetAtPath<Texture2D>(pathNrmAda);
            if (albAda != null && nrmAda != null)
            {
                Debug.Log("[World] Tekstur foto " + nama + " memakai cache " + ukuran + "px.");
                return (albAda, nrmAda);
            }
        }
        if (!File.Exists(pathSumber))
        {
            Debug.LogWarning("[World] Foto " + namaSumber + " tidak ada — pakai prosedural cadangan.");
            return BuatTeksturPBR(nama, 1024, (x, y, rnd) =>
            {
                float n = NoiseOktaf(x, y, 1024, benih);
                float v = 0.35f + n * 0.3f;
                return (new Color(v, v, v), n);
            }, benih);
        }
        var sumber = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        sumber.LoadImage(File.ReadAllBytes(pathSumber));
        int sw = sumber.width, sh = sumber.height;
        var pxSumber = sumber.GetPixels();
        Object.DestroyImmediate(sumber);

        Color SampelSumber(float u, float v)
        {
            float fx = ((u % 1f) + 1f) % 1f * (sw - 1), fy = ((v % 1f) + 1f) % 1f * (sh - 1);
            int x0 = Mathf.FloorToInt(fx), y0 = Mathf.FloorToInt(fy);
            int x1 = Mathf.Min(x0 + 1, sw - 1), y1 = Mathf.Min(y0 + 1, sh - 1);
            float tx = fx - x0, ty = fy - y0;
            Color a = pxSumber[y0 * sw + x0], b = pxSumber[y0 * sw + x1];
            Color c = pxSumber[y1 * sw + x0], d = pxSumber[y1 * sw + x1];
            return Color.Lerp(Color.Lerp(a, b, tx), Color.Lerp(c, d, tx), ty);
        }

        var alb = new Color[ukuran * ukuran];
        var tinggi = new float[ukuran * ukuran];
        // pass 1: resize
        var mentah = new Color[ukuran * ukuran];
        for (int y = 0; y < ukuran; y++)
        for (int x = 0; x < ukuran; x++)
            mentah[y * ukuran + x] = SampelSumber((x + 0.5f) / ukuran, (y + 0.5f) / ukuran);
        // pass 2: tileable — blend tepi dengan salinan bergeser setengah ukuran
        var tile = new Color[ukuran * ukuran];
        for (int y = 0; y < ukuran; y++)
        for (int x = 0; x < ukuran; x++)
        {
            float dx = Mathf.Min(x, ukuran - 1 - x) / (float)ukuran;
            float dy = Mathf.Min(y, ukuran - 1 - y) / (float)ukuran;
            float wx = Mathf.SmoothStep(0f, 0.16f, dx);
            float wy = Mathf.SmoothStep(0f, 0.16f, dy);
            Color c = mentah[y * ukuran + x];
            Color cx = mentah[y * ukuran + (x + ukuran / 2) % ukuran];
            Color cy = mentah[((y + ukuran / 2) % ukuran) * ukuran + x];
            Color cxy = mentah[((y + ukuran / 2) % ukuran) * ukuran + (x + ukuran / 2) % ukuran];
            Color hasil = Color.Lerp(Color.Lerp(cxy, cy, wx), Color.Lerp(cx, c, wx), wy);
            tile[y * ukuran + x] = hasil;
        }
        // pass 3: warna natural + detail mikro + peta tinggi (detail dihitung di grid 1024 lalu disampel bilinear — cepat)
        int gDet = 1024;
        var gridDetail = new float[gDet * gDet];
        for (int y = 0; y < gDet; y++)
        for (int x = 0; x < gDet; x++)
            gridDetail[y * gDet + x] = NoiseOktaf(x, y, gDet, benih);
        float SampelDetail(int x, int y)
        {
            float fx = (float)x / ukuran * (gDet - 1), fy = (float)y / ukuran * (gDet - 1);
            int x0 = Mathf.FloorToInt(fx), y0 = Mathf.FloorToInt(fy);
            int x1 = Mathf.Min(x0 + 1, gDet - 1), y1 = Mathf.Min(y0 + 1, gDet - 1);
            float tx = fx - x0, ty = fy - y0;
            float v00 = gridDetail[y0 * gDet + x0], v10 = gridDetail[y0 * gDet + x1];
            float v01 = gridDetail[y1 * gDet + x0], v11 = gridDetail[y1 * gDet + x1];
            return Mathf.Lerp(Mathf.Lerp(v00, v10, tx), Mathf.Lerp(v01, v11, tx), ty);
        }
        for (int y = 0; y < ukuran; y++)
        for (int x = 0; x < ukuran; x++)
        {
            Color c = tile[y * ukuran + x];
            float abu = c.grayscale;
            c = Color.Lerp(new Color(abu, abu, abu), c, 0.88f); // kurangi jenuh kartun
            c.r = Mathf.Clamp01((c.r - 0.5f) * 1.05f + 0.5f);
            c.g = Mathf.Clamp01((c.g - 0.5f) * 1.05f + 0.5f);
            c.b = Mathf.Clamp01((c.b - 0.5f) * 1.05f + 0.5f);
            float detail = SampelDetail(x, y);
            float faktor = 1f + (detail - 0.5f) * kekuatanDetail;
            alb[y * ukuran + x] = new Color(Mathf.Clamp01(c.r * faktor), Mathf.Clamp01(c.g * faktor), Mathf.Clamp01(c.b * faktor));
            tinggi[y * ukuran + x] = abu * 0.65f + detail * 0.35f;
        }
        var nrm = new Color[ukuran * ukuran];
        for (int y = 0; y < ukuran; y++)
        for (int x = 0; x < ukuran; x++)
        {
            float dx = tinggi[y * ukuran + (x + 1) % ukuran] - tinggi[y * ukuran + (x - 1 + ukuran) % ukuran];
            float dy = tinggi[((y + 1) % ukuran) * ukuran + x] - tinggi[((y - 1 + ukuran) % ukuran) * ukuran + x];
            var n = new Vector3(-dx * 2.2f, -dy * 2.2f, 1f).normalized;
            nrm[y * ukuran + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f);
        }
        Texture2D SimpanFoto(string sufiks, Color[] px, bool normalMap)
        {
            var tex = new Texture2D(ukuran, ukuran, TextureFormat.RGB24, true);
            tex.SetPixels(px);
            tex.Apply();
            string path = "Assets/Textures/" + nama + sufiks + ".png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.mipmapEnabled = true;
                if (normalMap) imp.textureType = TextureImporterType.NormalMap;
                imp.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                {
                    name = "Android", overridden = true, maxTextureSize = ukuran,
                    format = TextureImporterFormat.ASTC_6x6
                });
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        Debug.Log("[World] Tekstur foto " + nama + " " + ukuran + "px dari " + namaSumber + ".");
        return (SimpanFoto("", alb, false), SimpanFoto("_N", nrm, true));
    }

    static Material BuatBahanGunung()
    {
        int w = 64, h = 256;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, true);
        var px = new Color[w * h];
        for (int y = 0; y < h; y++)
        {
            float t = y / (float)(h - 1);
            Color c = t < 0.5f
                ? Color.Lerp(new Color(0.12f, 0.20f, 0.12f), new Color(0.20f, 0.30f, 0.22f), t * 2f)
                : Color.Lerp(new Color(0.20f, 0.30f, 0.22f), new Color(0.30f, 0.38f, 0.37f), (t - 0.5f) * 2f);
            for (int x = 0; x < w; x++) px[y * w + x] = c;
        }
        tex.SetPixels(px); tex.Apply();
        string path = "Assets/Textures/GradienGunung.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null) { imp.wrapMode = TextureWrapMode.Clamp; imp.SaveAndReimport(); }
        var grad = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        return BuatBahan("Bukit", Color.white, 0.05f, 0f, grad, new Vector2(3f, 1f));
    }

    static Texture2D BuatTeksturDaunAlpha(int ukuran, int benih)
    {
        var rnd = new System.Random(benih);
        var px = new Color[ukuran * ukuran];
        for (int i = 0; i < px.Length; i++) px[i] = new Color(0, 0, 0, 0);
        void Ellips(float cx, float cy, float panjang, float lebar, float sudut, Color warna)
        {
            int r = Mathf.CeilToInt(panjang);
            float cos = Mathf.Cos(sudut), sin = Mathf.Sin(sudut);
            for (int y = Mathf.Max(0, (int)(cy - r)); y < Mathf.Min(ukuran, (int)(cy + r)); y++)
            for (int x = Mathf.Max(0, (int)(cx - r)); x < Mathf.Min(ukuran, (int)(cx + r)); x++)
            {
                float dx = x - cx, dy = y - cy;
                float u = dx * cos + dy * sin;
                float v = -dx * sin + dy * cos;
                float t = u / panjang + 0.5f;
                if (t < 0f || t > 1f) continue;
                float batas = lebar * 0.5f * Mathf.Pow(Mathf.Sin(t * Mathf.PI), 0.65f);
                if (Mathf.Abs(v) <= batas)
                {
                    Color c = warna;
                    c.a = 1f;
                    px[y * ukuran + x] = c;
                }
            }
        }
        float skala = ukuran / 512f;
        for (int i = 0; i < 90; i++)
            Ellips((float)rnd.NextDouble() * ukuran, (float)rnd.NextDouble() * ukuran,
                (40f + (float)rnd.NextDouble() * 60f) * skala, (26f + (float)rnd.NextDouble() * 30f) * skala,
                (float)rnd.NextDouble() * 6.28f, new Color(0.07f, 0.14f, 0.06f));
        for (int i = 0; i < 750; i++)
        {
            float cx = ukuran * 0.5f + ((float)rnd.NextDouble() + (float)rnd.NextDouble() - 1f) * ukuran * 0.46f;
            float cy = ukuran * 0.5f + ((float)rnd.NextDouble() + (float)rnd.NextDouble() - 1f) * ukuran * 0.46f;
            float terang = (float)rnd.NextDouble();
            var warna = new Color(0.10f + terang * 0.13f, 0.24f + terang * 0.20f, 0.08f + terang * 0.08f);
            Ellips(cx, cy, (16f + (float)rnd.NextDouble() * 24f) * skala, (7f + (float)rnd.NextDouble() * 8f) * skala,
                (float)rnd.NextDouble() * 6.28f, warna);
        }
        for (int i = 0; i < 130; i++)
            Ellips((float)rnd.NextDouble() * ukuran, (float)rnd.NextDouble() * ukuran,
                (10f + (float)rnd.NextDouble() * 12f) * skala, (5f + (float)rnd.NextDouble() * 5f) * skala,
                (float)rnd.NextDouble() * 6.28f, new Color(0.30f, 0.48f, 0.20f));
        return SimpanTeksturAlpha("DaunAlpha", px, ukuran);
    }

    static Texture2D BuatTeksturBilahRumput(int ukuran, int benih)
    {
        var rnd = new System.Random(benih);
        var px = new Color[ukuran * ukuran];
        for (int i = 0; i < px.Length; i++) px[i] = new Color(0, 0, 0, 0);
        for (int b = 0; b < 110; b++)
        {
            float x0 = (float)rnd.NextDouble() * ukuran;
            float tinggi = ukuran * (0.45f + (float)rnd.NextDouble() * 0.55f);
            float lengkung = ((float)rnd.NextDouble() - 0.5f) * ukuran * 0.35f;
            float terang = (float)rnd.NextDouble();
            var warnaDasar = new Color(0.07f + terang * 0.05f, 0.16f + terang * 0.08f, 0.05f);
            var warnaUjung = new Color(0.16f + terang * 0.09f, 0.30f + terang * 0.10f, 0.09f);
            int langkah = Mathf.RoundToInt(tinggi);
            for (int i = 0; i < langkah; i++)
            {
                float t = i / tinggi;
                float cx = x0 + lengkung * t * t;
                float cy = t * tinggi;
                int lebar = Mathf.Max(1, Mathf.RoundToInt((1f - t) * 2f));
                Color c = Color.Lerp(warnaDasar, warnaUjung, t); c.a = 1f;
                for (int dx = -lebar; dx <= lebar; dx++)
                {
                    int x = Mathf.RoundToInt(cx) + dx, y = Mathf.RoundToInt(cy);
                    if (x >= 0 && x < ukuran && y >= 0 && y < ukuran) px[y * ukuran + x] = c;
                }
            }
        }
        return SimpanTeksturAlpha("BilahRumput", px, ukuran);
    }

    static Texture2D BuatTeksturAwan(int ukuran, int benih)
    {
        var px = new Color[ukuran * ukuran];
        for (int y = 0; y < ukuran; y++)
        for (int x = 0; x < ukuran; x++)
        {
            float n = NoiseOktaf(x, y, ukuran, benih);
            float dx = (x - ukuran * 0.5f) / (ukuran * 0.48f);
            float dy = (y - ukuran * 0.5f) / (ukuran * 0.30f);
            float radial = Mathf.Clamp01(1f - (dx * dx + dy * dy));
            float a = Mathf.SmoothStep(0.55f, 0.90f, n * 0.70f + radial * 0.40f) * radial * radial * radial;
            float terang = 0.82f + n * 0.18f - Mathf.Clamp01(-dy) * 0.12f;
            px[y * ukuran + x] = new Color(terang, terang, terang * 1.01f, a * 0.88f);
        }
        return SimpanTeksturAlpha("AwanFotoTex", px, ukuran);
    }

    static Texture2D SimpanTeksturAlpha(string nama, Color[] px, int ukuran)
    {
        var tex = new Texture2D(ukuran, ukuran, TextureFormat.RGBA32, true);
        tex.SetPixels(px); tex.Apply();
        string path = "Assets/Textures/" + nama + ".png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null)
        {
            imp.alphaIsTransparency = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.mipmapEnabled = true;
            imp.SetPlatformTextureSettings(new TextureImporterPlatformSettings
            {
                name = "Android", overridden = true, maxTextureSize = ukuran,
                format = TextureImporterFormat.ASTC_6x6
            });
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static Material BuatBahanAlpha(string nama, Texture2D tex, float cutoff)
    {
        var m = BuatBahan(nama, Color.white, 0.06f, 0f, tex);
        m.SetFloat("_AlphaClip", 1f);
        m.SetFloat("_Cutoff", cutoff);
        m.SetFloat("_Cull", 0f);
        m.EnableKeyword("_ALPHATEST_ON");
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material BuatBahanAwan(Texture2D tex)
    {
        string pathAwan = "Assets/Materials/AwanFoto.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(pathAwan);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(m, pathAwan);
        }
        m.SetTexture("_BaseMap", tex);
        m.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.92f));
        m.enableInstancing = true;
        m.SetFloat("_Surface", 1f); // Transparent
        m.SetFloat("_Blend", 0f);
        m.SetFloat("_SrcBlend", 5f);
        m.SetFloat("_DstBlend", 10f);
        m.SetFloat("_ZWrite", 0f);
        m.SetFloat("_Cull", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.SetOverrideTag("RenderType", "Transparent");
        m.renderQueue = 3000;
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", 0f);
        m.SetFloat("_ZWrite", 0f);
        m.SetFloat("_Cull", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = 3000;
        EditorUtility.SetDirty(m);
        return m;
    }

    // Tekstur PBR prosedural: albedo + normal map diturunkan dari peta tinggi.
    static (Texture2D albedo, Texture2D normal) BuatTeksturPBR(string nama, int ukuran,
        System.Func<int, int, System.Random, (Color warna, float tinggi)> lukis, int benih)
    {
        var rnd = new System.Random(benih);
        var alb = new Color[ukuran * ukuran];
        var tinggi = new float[ukuran * ukuran];
        for (int y = 0; y < ukuran; y++)
        for (int x = 0; x < ukuran; x++)
        {
            var (warna, t) = lukis(x, y, rnd);
            alb[y * ukuran + x] = warna;
            tinggi[y * ukuran + x] = t;
        }
        var nrm = new Color[ukuran * ukuran];
        for (int y = 0; y < ukuran; y++)
        for (int x = 0; x < ukuran; x++)
        {
            float dx = tinggi[y * ukuran + (x + 1) % ukuran] - tinggi[y * ukuran + (x - 1 + ukuran) % ukuran];
            float dy = tinggi[((y + 1) % ukuran) * ukuran + x] - tinggi[((y - 1 + ukuran) % ukuran) * ukuran + x];
            var n = new Vector3(-dx * 1.6f, -dy * 1.6f, 1f).normalized;
            nrm[y * ukuran + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f);
        }
        Texture2D Simpan(string sufiks, Color[] px, bool normalMap)
        {
            var tex = new Texture2D(ukuran, ukuran, TextureFormat.RGB24, true);
            tex.SetPixels(px);
            tex.Apply();
            string path = "Assets/Textures/" + nama + sufiks + ".png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.mipmapEnabled = true;
                if (normalMap) imp.textureType = TextureImporterType.NormalMap;
                imp.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                {
                    name = "Android", overridden = true, maxTextureSize = 512,
                    format = TextureImporterFormat.ASTC_6x6
                });
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        return (Simpan("", alb, false), Simpan("_N", nrm, true));
    }

    static Material BuatBahanPBR(string nama, (Texture2D albedo, Texture2D normal) tex, float halus, float metalik, Vector2 tiling)
    {
        var m = BuatBahan(nama, Color.white, halus, metalik, tex.albedo, tiling);
        m.SetTexture("_BumpMap", tex.normal);
        m.SetTextureScale("_BumpMap", tiling);
        m.SetFloat("_BumpScale", 0.9f);
        m.EnableKeyword("_NORMALMAP");
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material BuatBahan(string nama, Color warna, float halus, float metalik, Texture2D tex = null, Vector2? tiling = null)
    {
        string path = "Assets/Materials/" + nama + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.color = warna;
        m.enableInstancing = true; // GPU instancing untuk objek berulang (bantalan, pohon, pagar, dll.)
        m.SetFloat("_Smoothness", halus);
        m.SetFloat("_Metallic", metalik);
        if (tex != null)
        {
            m.SetTexture("_BaseMap", tex);
            if (tiling.HasValue) m.SetTextureScale("_BaseMap", tiling.Value);
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    public static Material AmbilBahan(string nama)
    {
        if (Bahan.TryGetValue(nama, out var m)) return m;
        m = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/" + nama + ".mat");
        if (m != null) Bahan[nama] = m;
        return m;
    }

    // ---------- Pembantu bentuk ----------
    public static GameObject Kotak(Transform induk, string nama, Vector3 pos, Vector3 ukuran, string bahan, bool collider = false, float rotY = 0f)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nama;
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        go.transform.localScale = ukuran;
        go.GetComponent<MeshRenderer>().sharedMaterial = AmbilBahan(bahan);
        if (!collider) Object.DestroyImmediate(go.GetComponent<BoxCollider>());
        go.isStatic = true;
        return go;
    }

    public static GameObject Silinder(Transform induk, string nama, Vector3 pos, float radius, float tinggi, string bahan, bool collider = false)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = nama;
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localScale = new Vector3(radius * 2f, tinggi * 0.5f, radius * 2f);
        go.GetComponent<MeshRenderer>().sharedMaterial = AmbilBahan(bahan);
        if (!collider) Object.DestroyImmediate(go.GetComponent<CapsuleCollider>());
        go.isStatic = true;
        return go;
    }

    public static GameObject Bola(Transform induk, string nama, Vector3 pos, Vector3 skala, string bahan, bool buangBayangan = true)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = nama;
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localScale = skala;
        var mr = go.GetComponent<MeshRenderer>();
        mr.sharedMaterial = AmbilBahan(bahan);
        if (!buangBayangan) mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        Object.DestroyImmediate(go.GetComponent<SphereCollider>());
        go.isStatic = true;
        return go;
    }

    static GameObject GabunganKotak(Transform induk, string nama, List<(Vector3 pos, Vector3 ukuran, float rotY)> daftar, string bahan)
    {
        var temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        var meshKubus = temp.GetComponent<MeshFilter>().sharedMesh;
        Object.DestroyImmediate(temp);
        var gabung = new CombineInstance[daftar.Count];
        for (int i = 0; i < daftar.Count; i++)
        {
            gabung[i] = new CombineInstance
            {
                mesh = meshKubus,
                transform = Matrix4x4.TRS(daftar[i].pos, Quaternion.Euler(0f, daftar[i].rotY, 0f), daftar[i].ukuran)
            };
        }
        var mesh = new Mesh { name = nama + "Mesh" };
        mesh.CombineMeshes(gabung, true, true);
        string path = "Assets/Materials/" + nama + ".asset";
        var lama = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (lama != null) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mesh, path);
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = AmbilBahan(bahan);
        go.isStatic = true;
        return go;
    }


    // ---------- Geometri bevel & bentuk realistis (Tahap 1.2) ----------
    static readonly Dictionary<string, Mesh> CacheBevel = new Dictionary<string, Mesh>();

    static Mesh BuatMeshBevel(Vector3 ukuran, float radius, float skalaUV)
    {
        string kunci = ukuran.ToString("F2") + "|" + radius.ToString("F3") + "|" + skalaUV.ToString("F2");
        if (CacheBevel.TryGetValue(kunci, out var ada)) return ada;
        Vector3 h = ukuran * 0.5f;
        float b = Mathf.Min(radius, Mathf.Min(h.x, Mathf.Min(h.y, h.z)) * 0.45f);
        Vector3 i = h - Vector3.one * b;
        // 24 titik: tiap sudut 3 titik (x/y/z)
        var titik = new Dictionary<(int, int, int), Vector3[]>();
        foreach (int a in new[] { -1, 1 }) foreach (int bb in new[] { -1, 1 }) foreach (int c in new[] { -1, 1 })
        {
            titik[(a, bb, c)] = new[]
            {
                new Vector3(a * h.x, bb * i.y, c * i.z),
                new Vector3(a * i.x, bb * h.y, c * i.z),
                new Vector3(a * i.x, bb * i.y, c * h.z),
            };
        }
        var verts = new List<Vector3>();
        var idxTitik = new Dictionary<(int, int, int, int), int>();
        int Idx(int a, int bb, int c, int sumbu)
        {
            var k = (a, bb, c, sumbu);
            if (!idxTitik.TryGetValue(k, out int id)) { id = verts.Count; verts.Add(titik[(a, bb, c)][sumbu]); idxTitik[k] = id; }
            return id;
        }
        var tris = new List<int>();
        void Quad(int a1, int b1, int c1, int s1, int a2, int b2, int c2, int s2, int a3, int b3, int c3, int s3, int a4, int b4, int c4, int s4)
        {
            tris.Add(Idx(a1, b1, c1, s1)); tris.Add(Idx(a2, b2, c2, s2)); tris.Add(Idx(a3, b3, c3, s3));
            tris.Add(Idx(a1, b1, c1, s1)); tris.Add(Idx(a3, b3, c3, s3)); tris.Add(Idx(a4, b4, c4, s4));
        }
        // 6 wajah
        Quad(1,-1,-1,0, 1,1,-1,0, 1,1,1,0, 1,-1,1,0);          // +X
        Quad(-1,-1,1,0, -1,1,1,0, -1,1,-1,0, -1,-1,-1,0);    // -X
        Quad(-1,1,-1,1, -1,1,1,1, 1,1,1,1, 1,1,-1,1);        // +Y
        Quad(-1,-1,1,1, -1,-1,-1,1, 1,-1,-1,1, 1,-1,1,1);    // -Y
        Quad(-1,-1,1,2, 1,-1,1,2, 1,1,1,2, -1,1,1,2);        // +Z
        Quad(1,-1,-1,2, -1,-1,-1,2, -1,1,-1,2, 1,1,-1,2);    // -Z
        // 12 tepi bevel
        foreach (int bb in new[] { -1, 1 }) foreach (int c in new[] { -1, 1 })
        {
            if (bb * c > 0) Quad(-1,bb,c,1, 1,bb,c,1, 1,bb,c,2, -1,bb,c,2);
            else Quad(1,bb,c,1, -1,bb,c,1, -1,bb,c,2, 1,bb,c,2);
        }
        foreach (int a in new[] { -1, 1 }) foreach (int c in new[] { -1, 1 })
        {
            if (a * c > 0) Quad(a,-1,c,0, a,1,c,0, a,1,c,2, a,-1,c,2);
            else Quad(a,1,c,0, a,-1,c,0, a,-1,c,2, a,1,c,2);
        }
        foreach (int a in new[] { -1, 1 }) foreach (int bb in new[] { -1, 1 })
        {
            if (a * bb > 0) Quad(a,bb,-1,0, a,bb,1,0, a,bb,1,1, a,bb,-1,1);
            else Quad(a,bb,1,0, a,bb,-1,0, a,bb,-1,1, a,bb,1,1);
        }
        // 8 sudut
        foreach (int a in new[] { -1, 1 }) foreach (int bb in new[] { -1, 1 }) foreach (int c in new[] { -1, 1 })
        {
            if (a * bb * c > 0) { tris.Add(Idx(a,bb,c,0)); tris.Add(Idx(a,bb,c,1)); tris.Add(Idx(a,bb,c,2)); }
            else { tris.Add(Idx(a,bb,c,0)); tris.Add(Idx(a,bb,c,2)); tris.Add(Idx(a,bb,c,1)); }
        }
        var mesh = new Mesh { name = "BevelMesh" };
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        var normals = mesh.normals;
        var uvs = new Vector2[verts.Count];
        for (int v = 0; v < verts.Count; v++)
        {
            Vector3 n = normals[v], p = verts[v];
            float ax = Mathf.Abs(n.x), ay = Mathf.Abs(n.y), az = Mathf.Abs(n.z);
            if (ax >= ay && ax >= az) uvs[v] = new Vector2(p.z / skalaUV + 0.5f, p.y / skalaUV + 0.5f);
            else if (ay >= az) uvs[v] = new Vector2(p.x / skalaUV + 0.5f, p.z / skalaUV + 0.5f);
            else uvs[v] = new Vector2(p.x / skalaUV + 0.5f, p.y / skalaUV + 0.5f);
        }
        mesh.SetUVs(0, uvs);
        mesh.RecalculateBounds();
        string path = "Assets/Materials/Bevel_" + Mathf.Abs(kunci.GetHashCode()) + ".asset";
        var lama = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (lama != null) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mesh, path);
        CacheBevel[kunci] = mesh;
        return mesh;
    }

    public static GameObject KotakBevel(Transform induk, string nama, Vector3 pos, Vector3 ukuran, string bahan,
        float radius = 0.04f, bool collider = false, float rotY = 0f, float skalaUV = 2.2f)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        go.AddComponent<MeshFilter>().sharedMesh = BuatMeshBevel(ukuran, radius, skalaUV);
        go.AddComponent<MeshRenderer>().sharedMaterial = AmbilBahan(bahan);
        if (collider)
        {
            var bc = go.AddComponent<BoxCollider>();
            bc.size = ukuran;
        }
        go.isStatic = true;
        return go;
    }

    // Segitiga atap (gable) prismatik: lebar X, tinggi Y, tebal Z.
    public static GameObject SegitigaAtap(Transform induk, string nama, Vector3 pos, float lebar, float tinggi, float tebal, string bahan, float rotY = 0f)
    {
        float w = lebar * 0.5f, t = tebal * 0.5f;
        var v = new[]
        {
            new Vector3(-w, 0, t), new Vector3(w, 0, t), new Vector3(0, tinggi, t),
            new Vector3(-w, 0, -t), new Vector3(w, 0, -t), new Vector3(0, tinggi, -t),
        };
        var tris = new[]
        {
            0,1,2, 4,3,5,
            0,3,4, 0,4,1,
            1,4,5, 1,5,2,
            2,5,3, 2,3,0,
        };
        var mesh = new Mesh { name = "SegitigaAtapMesh" };
        mesh.SetVertices(v);
        mesh.SetTriangles(tris, 0);
        var uvs = new Vector2[v.Length];
        for (int i = 0; i < v.Length; i++) uvs[i] = new Vector2(v[i].x / 2.2f + 0.5f, v[i].y / 2.2f);
        mesh.SetUVs(0, uvs);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        string path = "Assets/Materials/Segitiga_" + Mathf.Abs((lebar + tinggi * 7f + tebal * 13f).GetHashCode()) + ".asset";
        var lama = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (lama != null) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mesh, path);
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = AmbilBahan(bahan);
        go.isStatic = true;
        return go;
    }

    public static GameObject QuadDaun(Transform induk, string nama, Vector3 pos, float lebar, float tinggi, string bahan, Vector3 rotEuler)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
        go.name = nama;
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(rotEuler);
        go.transform.localScale = new Vector3(lebar, tinggi, 1f);
        var mr = go.GetComponent<MeshRenderer>();
        mr.sharedMaterial = AmbilBahan(bahan);
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        Object.DestroyImmediate(go.GetComponent<MeshCollider>());
        go.isStatic = true;
        return go;
    }

    static GameObject GabunganQuad(Transform induk, string nama, List<Matrix4x4> daftar, string bahan)
    {
        var temp = GameObject.CreatePrimitive(PrimitiveType.Quad);
        var meshQuad = temp.GetComponent<MeshFilter>().sharedMesh;
        Object.DestroyImmediate(temp);
        var gabung = new CombineInstance[daftar.Count];
        for (int i = 0; i < daftar.Count; i++)
            gabung[i] = new CombineInstance { mesh = meshQuad, transform = daftar[i] };
        var mesh = new Mesh { name = nama + "Mesh" };
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.CombineMeshes(gabung, true, true);
        string path = "Assets/Materials/" + nama + ".asset";
        var lama = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (lama != null) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mesh, path);
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = AmbilBahan(bahan);
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        go.isStatic = true;
        return go;
    }

    // Gunung kerucut bernoise dengan UV gradien ketinggian (kabut atmosfer memberi kesan jauh).
    static GameObject BuatGunung(Transform induk, Vector3 pos, float radius, float tinggi, int benih)
    {
        int seg = 28, cincin = 5;
        var verts = new List<Vector3>();
        var uvs = new List<Vector2>();
        var tris = new List<int>();
        for (int r = 0; r <= cincin; r++)
        {
            float t = r / (float)cincin;
            float rad = radius * (1f - t * 0.92f);
            float y = tinggi * Mathf.Pow(t, 1.25f);
            for (int sIdx = 0; sIdx <= seg; sIdx++)
            {
                float ang = sIdx / (float)seg * Mathf.PI * 2f;
                float noise = 0.70f + NoiseOktaf(sIdx * 37 % 512, r * 91, 512, benih) * 0.55f;
                float rr = rad * noise;
                verts.Add(new Vector3(Mathf.Cos(ang) * rr, y, Mathf.Sin(ang) * rr));
                uvs.Add(new Vector2(sIdx / (float)seg * 3f, t));
            }
        }
        for (int r = 0; r < cincin; r++)
        for (int sIdx = 0; sIdx < seg; sIdx++)
        {
            int a = r * (seg + 1) + sIdx, b = a + 1, c = a + seg + 1, d = c + 1;
            tris.Add(a); tris.Add(c); tris.Add(b);
            tris.Add(b); tris.Add(c); tris.Add(d);
        }
        var mesh = new Mesh { name = "GunungMesh" };
        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        string path = "Assets/Materials/Gunung_" + benih + ".asset";
        var lama = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (lama != null) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mesh, path);
        var go = new GameObject("Gunung");
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = AmbilBahan("Bukit");
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        go.isStatic = true;
        return go;
    }

    static readonly Dictionary<string, Material> BahanTeks = new Dictionary<string, Material>();

    // Material teks URP Unlit transparan per warna: terpotong dari belakang (tidak tembus dinding,
    // tidak tampil terbalik dari sisi belakang) — menggantikan material font bawaan yang tembus pandang.
    static Material AmbilBahanTeks(Color warna)
    {
        string kunci = ColorUtility.ToHtmlStringRGB(warna);
        if (BahanTeks.TryGetValue(kunci, out var ada)) return ada;
        string path = "Assets/Materials/Teks_" + kunci + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(m, path);
        }
        if (FontBawaan != null && FontBawaan.material != null)
            m.SetTexture("_BaseMap", FontBawaan.material.mainTexture);
        m.SetColor("_BaseColor", warna);
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", 0f);
        m.SetFloat("_ZWrite", 0f);
        m.SetFloat("_Cull", 2f);
        m.SetFloat("_AlphaClip", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = 3000;
        EditorUtility.SetDirty(m);
        BahanTeks[kunci] = m;
        return m;
    }

    public static GameObject Teks3D(Transform induk, string nama, string isi, Vector3 pos, float ukuran, Color warna, float rotY = 0f)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        var tm = go.AddComponent<TextMesh>();
        tm.text = isi;
        tm.font = FontBawaan;
        tm.fontSize = 64;
        tm.characterSize = ukuran;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = warna;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = AmbilBahanTeks(warna);
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }

    // ---------- Dunia ----------
    public struct HasilDunia
    {
        public CrossingController Perlintasan;
        public TrainController Kereta;
        public GameObject Pemain;
        public PlayerController KontrolPemain;
    }

    public static HasilDunia BangunDunia(bool denganPemain)
    {
        var hasil = new HasilDunia();
        var akar = new GameObject("Dunia").transform;

        BuatLangitDanCahaya(akar);
        BuatTanahDanJalan(akar);
        BuatRel(akar);
        hasil.Perlintasan = BuatPerlintasan(akar);
        BuatPosPenjaga(akar);
        BuatRambu(akar);
        BuatTiangListrik(akar);
        BuatPagar(akar);
        BuatPohonDanSemak(akar);
        BuatRumah(akar);
        BuatBukitDanAwan(akar);
        hasil.Kereta = BuatKereta(akar);

        if (denganPemain)
        {
            hasil.Pemain = BuatPemain(akar, out var kp);
            hasil.KontrolPemain = kp;
            hasil.Kereta.pemain = hasil.Pemain.transform;
        }
        return hasil;
    }

    static void BuatLangitDanCahaya(Transform akar)
    {
        string pathLangit = "Assets/Materials/LangitSiang.mat";
        var langit = AssetDatabase.LoadAssetAtPath<Material>(pathLangit);
        if (langit == null)
        {
            langit = new Material(Shader.Find("Skybox/Procedural"));
            AssetDatabase.CreateAsset(langit, pathLangit);
        }
        langit.SetFloat("_SunSize", 0.04f);
        langit.SetFloat("_SunSizeConvergence", 6f);
        langit.SetFloat("_AtmosphereThickness", 0.85f);
        langit.SetColor("_SkyTint", new Color(0.28f, 0.47f, 0.82f));
        langit.SetColor("_GroundColor", new Color(0.28f, 0.32f, 0.24f));
        langit.SetFloat("_Exposure", 1.12f);
        RenderSettings.skybox = langit;
        BuatSkyboxGradien();
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.48f, 0.58f, 0.78f);
        RenderSettings.ambientEquatorColor = new Color(0.50f, 0.52f, 0.44f);
        RenderSettings.ambientGroundColor = new Color(0.26f, 0.27f, 0.21f);
        RenderSettings.ambientIntensity = 0.95f;
        RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Skybox;
        RenderSettings.reflectionIntensity = 0.8f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.66f, 0.74f, 0.86f);
        RenderSettings.fogStartDistance = 80f;
        RenderSettings.fogEndDistance = 320f;

        var matahari = new GameObject("Matahari");
        matahari.transform.SetParent(akar, false);
        matahari.transform.rotation = Quaternion.Euler(52f, -35f, 0f);
        var cahaya = matahari.AddComponent<Light>();
        cahaya.type = LightType.Directional;
        cahaya.color = new Color(1f, 0.95f, 0.86f);
        cahaya.intensity = 1.7f;
        cahaya.shadows = LightShadows.Soft;
        cahaya.shadowStrength = 0.95f;
        cahaya.shadowBias = 0.05f;
        cahaya.shadowNormalBias = 0.35f;
        RenderSettings.sun = cahaya;

        BuatReflectionProbe(akar, "ProbePerlintasan", new Vector3(0f, 2.2f, 0f), new Vector3(34f, 9f, 34f));
        BuatReflectionProbe(akar, "ProbePos", new Vector3(7.5f, 2.2f, -7.5f), new Vector3(16f, 8f, 16f));
        BuatReflectionProbe(akar, "ProbeRelTimur", new Vector3(40f, 2.2f, 0f), new Vector3(30f, 8f, 16f));
        BuatReflectionProbe(akar, "ProbeRelBarat", new Vector3(-40f, 2.2f, 0f), new Vector3(30f, 8f, 16f));
    }


    // Skybox gradien equirect foto-realistis: siang biru cerah, senja ungu-oranye (dimuat WaktuHariManager via Resources).
    static void BuatSkyboxGradien()
    {
        Directory.CreateDirectory("Assets/Resources");
        BuatSatuSkybox("LangitSiangTex", false);
        BuatSatuSkybox("LangitSenjaTex", true);
    }

    static void BuatSatuSkybox(string nama, bool senja)
    {
        int w = 2048, h = 1024;
        var px = new Color[w * h];
        for (int y = 0; y < h; y++)
        {
            float v = y / (float)(h - 1); // 0 bawah, 1 atas
            Color c;
            if (!senja)
            {
                if (v > 0.55f) c = Color.Lerp(new Color(0.36f, 0.58f, 0.90f), new Color(0.16f, 0.36f, 0.78f), (v - 0.55f) / 0.45f);
                else if (v > 0.48f) c = Color.Lerp(new Color(0.78f, 0.86f, 0.96f), new Color(0.36f, 0.58f, 0.90f), (v - 0.48f) / 0.07f);
                else c = Color.Lerp(new Color(0.30f, 0.34f, 0.26f), new Color(0.78f, 0.86f, 0.96f), v / 0.48f);
            }
            else
            {
                if (v > 0.62f) c = Color.Lerp(new Color(0.30f, 0.24f, 0.50f), new Color(0.12f, 0.12f, 0.30f), (v - 0.62f) / 0.38f);
                else if (v > 0.52f) c = Color.Lerp(new Color(0.96f, 0.55f, 0.30f), new Color(0.30f, 0.24f, 0.50f), (v - 0.52f) / 0.10f);
                else if (v > 0.47f) c = Color.Lerp(new Color(1.0f, 0.72f, 0.38f), new Color(0.96f, 0.55f, 0.30f), (v - 0.47f) / 0.05f);
                else c = Color.Lerp(new Color(0.16f, 0.12f, 0.12f), new Color(1.0f, 0.72f, 0.38f), v / 0.47f);
            }
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)w;
                // pijar matahari di sekitar horizon (u 0.72) + pita awan tipis
                float du = Mathf.Abs(u - 0.72f); du = Mathf.Min(du, 1f - du);
                float dv = v - (senja ? 0.50f : 0.62f);
                float pijar = Mathf.Exp(-(du * du * 22f + dv * dv * 80f));
                Color hasil = c + (senja ? new Color(1f, 0.62f, 0.30f) : new Color(1f, 0.97f, 0.88f)) * pijar * (senja ? 0.50f : 0.35f);
                float pita = NoiseOktaf(x / 16, y / 8, 128, senja ? 401 : 402);
                if (v > 0.52f && v < 0.78f)
                    hasil = Color.Lerp(hasil, senja ? new Color(0.98f, 0.70f, 0.52f) : new Color(1f, 1f, 1f), Mathf.SmoothStep(0.58f, 0.88f, pita) * 0.30f);
                px[y * w + x] = hasil;
            }
        }
        var tex = new Texture2D(w, h, TextureFormat.RGB24, true);
        tex.SetPixels(px); tex.Apply();
        string path = "Assets/Resources/" + nama + ".png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null)
        {
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.mipmapEnabled = true;
            imp.SetPlatformTextureSettings(new TextureImporterPlatformSettings
            {
                name = "Android", overridden = true, maxTextureSize = 2048,
                format = TextureImporterFormat.ASTC_6x6
            });
            imp.SaveAndReimport();
        }
        var texAset = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        string pathMat = "Assets/Resources/" + nama + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(pathMat);
        if (m == null)
        {
            var shader = Shader.Find("Skybox/Panoramic");
            if (shader == null) { Debug.LogWarning("[World] Skybox/Panoramic tidak ditemukan."); return; }
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, pathMat);
        }
        m.SetTexture("_Tex", texAset);
        m.SetTexture("_MainTex", texAset);
        m.SetFloat("_Exposure", senja ? 1.05f : 1.12f);
        m.SetFloat("_Rotation", 0f);
        m.SetFloat("_Mapping", 1f); // 1 = Latitude-Longitude (equirect)
        m.SetFloat("_ImageType", 0f); // 0 = 360 derajat
        EditorUtility.SetDirty(m);
    }

    static void BuatReflectionProbe(Transform induk, string nama, Vector3 posisi, Vector3 ukuran)
    {
        var go = new GameObject(nama);
        go.transform.SetParent(induk, false);
        go.transform.localPosition = posisi;
        var probe = go.AddComponent<ReflectionProbe>();
        probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
        probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;
        probe.timeSlicingMode = UnityEngine.Rendering.ReflectionProbeTimeSlicingMode.AllFacesAtOnce;
        probe.boxProjection = true;
        probe.size = ukuran;
        probe.center = Vector3.zero;
        probe.resolution = 128;
        probe.hdr = true;
        probe.intensity = 0.9f;
        probe.blendDistance = 3f;
        probe.nearClipPlane = 0.3f;
        probe.farClipPlane = 220f;
        probe.cullingMask = ~0;
    }

    static void BuatTanahDanJalan(Transform akar)
    {
        var tanah = Kotak(akar, "TanahRumput", new Vector3(0f, -0.25f, 0f), new Vector3(LebarDunia, 0.5f, LebarDunia), "Rumput", collider: true);
        tanah.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        Kotak(akar, "JalanAspal", new Vector3(0f, 0.015f, 0f), new Vector3(7f, 0.03f, LebarDunia), "Aspal", collider: true);

        var garis = new List<(Vector3, Vector3, float)>();
        for (float z = -195f; z <= 195f; z += 6f)
        {
            if (Mathf.Abs(z) < 8f) continue;
            garis.Add((new Vector3(0f, 0.04f, z), new Vector3(0.18f, 0.012f, 3f), 0f));
        }
        GabunganKotak(akar, "GarisTengahJalan", garis, "Putih");
        Kotak(akar, "GarisTepiKiri", new Vector3(-3.3f, 0.04f, 0f), new Vector3(0.15f, 0.012f, LebarDunia), "Putih");
        Kotak(akar, "GarisTepiKanan", new Vector3(3.3f, 0.04f, 0f), new Vector3(0.15f, 0.012f, LebarDunia), "Putih");

        // trotoar beton + saluran drainase + bahu tanah di kedua sisi jalan
        foreach (float tanda in new[] { -1f, 1f })
        {
            Kotak(akar, "Trotoar", new Vector3(tanda * 4.35f, 0.07f, 0f), new Vector3(1.5f, 0.14f, LebarDunia), "Beton", collider: true);
            Kotak(akar, "Drainase", new Vector3(tanda * 5.35f, 0.03f, 0f), new Vector3(0.5f, 0.06f, LebarDunia), "AbuGelap");
            Kotak(akar, "BahuTanah", new Vector3(tanda * 6.3f, 0.02f, 0f), new Vector3(1.4f, 0.04f, LebarDunia), "TanahFoto");
            // nat trotoar berkala
            var nat = new List<(Vector3, Vector3, float)>();
            for (float z = -196f; z <= 196f; z += 4f)
                nat.Add((new Vector3(tanda * 4.35f, 0.145f, z), new Vector3(1.5f, 0.008f, 0.05f), 0f));
            GabunganKotak(akar, "NatTrotoar" + (tanda < 0 ? "Kiri" : "Kanan"), nat, "AbuGelap");
        }
        // bahu tanah sepanjang rel
        foreach (float tanda in new[] { -1f, 1f })
            Kotak(akar, "BahuRel", new Vector3(0f, 0.015f, tanda * 6.2f), new Vector3(LebarDunia, 0.03f, 2.6f), "TanahFoto");

        Kotak(akar, "PelataranPos", new Vector3(7.5f, 0.02f, -7.5f), new Vector3(7f, 0.04f, 7f), "Beton", collider: true);
        Silinder(akar, "PetakTanah1", new Vector3(-9f, 0.015f, 9f), 3.2f, 0.03f, "TanahFoto");
        Silinder(akar, "PetakTanah2", new Vector3(12f, 0.015f, 8f), 2.4f, 0.03f, "TanahFoto");
    }

    static void BalasTrapesiumEditor(Transform akar, float x0, float x1)
    {
        float y0 = 0f, y1 = 0.20f, bBawah = 2.9f, bAtas = 1.85f;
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
        Kuad(new Vector3(x0, y1, -bAtas), new Vector3(x1, y1, -bAtas), new Vector3(x1, y1, bAtas), new Vector3(x0, y1, bAtas));
        Kuad(new Vector3(x0, y0, -bBawah), new Vector3(x1, y0, -bBawah), new Vector3(x1, y1, -bAtas), new Vector3(x0, y1, -bAtas));
        Kuad(new Vector3(x0, y1, bAtas), new Vector3(x1, y1, bAtas), new Vector3(x1, y0, bBawah), new Vector3(x0, y0, bBawah));
        Kuad(new Vector3(x0, y0, -bBawah), new Vector3(x0, y1, -bAtas), new Vector3(x0, y1, bAtas), new Vector3(x0, y0, bBawah));
        Kuad(new Vector3(x1, y0, bBawah), new Vector3(x1, y1, bAtas), new Vector3(x1, y1, -bAtas), new Vector3(x1, y0, -bBawah));
        var mesh = new Mesh { name = "BalasTrapesium" };
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        var go = new GameObject("BalasTrapesium");
        go.transform.SetParent(akar, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = Bahan["Kerikil"];
        go.AddComponent<MeshCollider>();
    }

    static void BuatRel(Transform akar)
    {
        // 1.2.2 — SATU jalur tunggal rapi seperti rel sungguhan:
        // balas trapesium bahu miring bersih, bantalan beton seragam 0,65 m sejajar sempurna,
        // penambat di tiap bantalan, rel baja berprofil + kepala mengkilap bekas roda.
        BalasTrapesiumEditor(akar, -200f, 205f);

        var bantalanBeton = new List<(Vector3, Vector3, float)>();
        var penambat = new List<(Vector3, Vector3, float)>();
        for (float x = -199.6f; x <= 204.6f; x += 0.65f)
        {
            if (Mathf.Abs(x) < 4.1f) continue;
            bantalanBeton.Add((new Vector3(x, 0.26f, 0f), new Vector3(0.24f, 0.12f, 2.4f), 0f));
            foreach (float dz in new[] { -0.62f, -0.45f, 0.45f, 0.62f })
                penambat.Add((new Vector3(x, 0.335f, dz), new Vector3(0.10f, 0.035f, 0.09f), 0f));
        }
        GabunganKotak(akar, "BantalanRelBeton", bantalanBeton, "BantalanBeton");
        GabunganKotak(akar, "PenambatRel", penambat, "Hitam");

        // rel baja berprofil: kaki lebar + badan + kepala mengkilap (permukaan kontak roda)
        foreach (float dz in new[] { -0.5335f, 0.5335f })
        {
            Kotak(akar, "KakiRel", new Vector3(2.5f, 0.335f, dz), new Vector3(405f, 0.03f, 0.14f), "RelBaja");
            Kotak(akar, "RelBaja", new Vector3(2.5f, 0.39f, dz), new Vector3(405f, 0.08f, 0.07f), "RelBaja");
            Kotak(akar, "KepalaRel", new Vector3(2.5f, TinggiRelAtas - 0.005f, dz), new Vector3(405f, 0.01f, 0.05f), "RelKepala");
        }

        // dek perlintasan rata jalan: rel tertanam rapi, papan di antara & samping rel
        Kotak(akar, "DekPerlintasan", new Vector3(0f, 0.20f, 0f), new Vector3(7.4f, 0.40f, 10.2f), "Beton", collider: true);
        Kotak(akar, "PapanAntaraRel", new Vector3(0f, 0.405f, 0f), new Vector3(7.4f, 0.02f, 0.95f), "Kayu");
        Kotak(akar, "PapanSampingRelA", new Vector3(0f, 0.405f, -0.95f), new Vector3(7.4f, 0.02f, 0.7f), "Kayu");
        Kotak(akar, "PapanSampingRelB", new Vector3(0f, 0.405f, 0.95f), new Vector3(7.4f, 0.02f, 0.7f), "Kayu");
        // tanjakan kecil jalan ke dek
        foreach (float tanda in new[] { -1f, 1f })
        {
            var tanjakan = Kotak(akar, "TanjakanDek", new Vector3(0f, 0.10f, tanda * 6.2f), new Vector3(7f, 0.05f, 2.4f), "Aspal", collider: true);
            tanjakan.transform.localRotation = Quaternion.Euler(tanda * -9f, 0f, 0f);
        }
    }

    static CrossingController BuatPerlintasan(Transform akar)
    {
        var go = new GameObject("Perlintasan");
        go.transform.SetParent(akar, false);
        var kontrol = go.AddComponent<CrossingController>();

        var poros = new List<Transform>();
        var lampuKiri = new List<Renderer>();
        var lampuKanan = new List<Renderer>();
        var cahaya = new List<Light>();

        // dua unit palang diagonal
        var unit = new (Vector3 pos, float rotY)[]
        {
            (new Vector3(4.5f, 0f, -5.9f), 180f),
            (new Vector3(-4.5f, 0f, 5.9f), 0f),
        };
        foreach (var u in unit)
        {
            var unitGo = new GameObject("UnitPalang");
            unitGo.transform.SetParent(go.transform, false);
            unitGo.transform.localPosition = u.pos;
            unitGo.transform.localRotation = Quaternion.Euler(0f, u.rotY, 0f);

            // tiang + kotak mesin
            KotakBevel(unitGo.transform, "FondasiPalang", new Vector3(0f, 0.09f, 0f), new Vector3(0.85f, 0.18f, 0.75f), "Beton", 0.02f, collider: true);
            KotakBevel(unitGo.transform, "KotakMesin", new Vector3(0f, 0.68f, 0f), new Vector3(0.55f, 1.1f, 0.45f), "Putih", 0.03f, collider: true);
            Kotak(unitGo.transform, "GarisMesin", new Vector3(0f, 0.85f, 0.24f), new Vector3(0.57f, 0.18f, 0.02f), "Merah");
            Silinder(unitGo.transform, "TiangSinyal", new Vector3(0f, 1.9f, -0.45f), 0.06f, 3.8f, "AbuGelap");

            // poros lengan palang (berputar)
            var porosGo = new GameObject("PorosPalang");
            porosGo.transform.SetParent(unitGo.transform, false);
            porosGo.transform.localPosition = new Vector3(0f, 1.12f, 0f);
            poros.Add(porosGo.transform);
            // lengan bergaris merah-putih sepanjang +X lokal
            for (int i = 0; i < 6; i++)
            {
                float x = 0.45f + i * 0.78f;
                Kotak(porosGo.transform, "LenganPalang" + i, new Vector3(x, 0f, 0f),
                    new Vector3(0.78f, 0.16f, 0.05f), i % 2 == 0 ? "Merah" : "Putih");
            }
            Kotak(porosGo.transform, "BebanPenyeimbang", new Vector3(-0.45f, 0f, 0f), new Vector3(0.5f, 0.3f, 0.12f), "Hitam");
            Bola(porosGo.transform, "LampuUjungPalang", new Vector3(4.75f, 0f, 0f), Vector3.one * 0.16f, "LampuMerah");
            for (int i = 0; i < 5; i++)
            {
                Bola(porosGo.transform, "ReflektorPalang", new Vector3(0.85f + i * 0.95f, 0f, 0.045f), Vector3.one * 0.09f, "ReflektorMerah");
                Bola(porosGo.transform, "ReflektorPalangB", new Vector3(0.85f + i * 0.95f, 0f, -0.045f), Vector3.one * 0.09f, "ReflektorMerah");
            }
            Kotak(porosGo.transform, "PenyanggaPalang", new Vector3(4.55f, -0.45f, 0f), new Vector3(0.06f, 0.9f, 0.06f), "AbuGelap");

            // papan silang (crossbuck) + rumah lampu
            var silang = new GameObject("PapanSilang");
            silang.transform.SetParent(unitGo.transform, false);
            silang.transform.localPosition = new Vector3(0f, 3.55f, -0.45f);
            var papanA = Kotak(silang.transform, "SilangA", Vector3.zero, new Vector3(1.5f, 0.22f, 0.04f), "Putih");
            papanA.transform.localRotation = Quaternion.Euler(0f, 0f, 38f);
            var papanB = Kotak(silang.transform, "SilangB", Vector3.zero, new Vector3(1.5f, 0.22f, 0.04f), "Putih");
            papanB.transform.localRotation = Quaternion.Euler(0f, 0f, -38f);

            KotakBevel(unitGo.transform, "RumahLampu", new Vector3(0f, 2.85f, -0.45f), new Vector3(0.85f, 0.42f, 0.22f), "Hitam", 0.03f);
            for (int i = 0; i < 4; i++)
                Kotak(unitGo.transform, "AnakTanggaTiang", new Vector3(0.12f, 0.7f + i * 0.42f, -0.45f), new Vector3(0.22f, 0.04f, 0.04f), "AbuGelap");
            var lk = Bola(unitGo.transform, "LampuKiri", new Vector3(-0.22f, 2.85f, -0.58f), Vector3.one * 0.24f, "LampuMerah");
            var lr = Bola(unitGo.transform, "LampuKanan", new Vector3(0.22f, 2.85f, -0.58f), Vector3.one * 0.24f, "LampuMerah");
            lampuKiri.Add(lk.GetComponent<MeshRenderer>());
            lampuKanan.Add(lr.GetComponent<MeshRenderer>());
            // lampu juga menghadap arah berlawanan
            var lk2 = Bola(unitGo.transform, "LampuKiriB", new Vector3(-0.22f, 2.85f, -0.32f), Vector3.one * 0.24f, "LampuMerah");
            var lr2 = Bola(unitGo.transform, "LampuKananB", new Vector3(0.22f, 2.85f, -0.32f), Vector3.one * 0.24f, "LampuMerah");
            lampuKiri.Add(lk2.GetComponent<MeshRenderer>());
            lampuKanan.Add(lr2.GetComponent<MeshRenderer>());

            var cahayaGo = new GameObject("CahayaPeringatan");
            cahayaGo.transform.SetParent(unitGo.transform, false);
            cahayaGo.transform.localPosition = new Vector3(0f, 2.85f, -0.45f);
            var pl = cahayaGo.AddComponent<Light>();
            pl.type = LightType.Point;
            pl.color = new Color(1f, 0.15f, 0.1f);
            pl.range = 9f;
            pl.intensity = 0f;
            cahaya.Add(pl);
            var cahayaGo2 = new GameObject("CahayaPeringatan2");
            cahayaGo2.transform.SetParent(unitGo.transform, false);
            cahayaGo2.transform.localPosition = new Vector3(0f, 2.85f, -0.45f);
            var pl2 = cahayaGo2.AddComponent<Light>();
            pl2.type = LightType.Point;
            pl2.color = new Color(1f, 0.15f, 0.1f);
            pl2.range = 9f;
            pl2.intensity = 0f;
            cahaya.Add(pl2);

            // kotak bel
            Kotak(unitGo.transform, "KotakBel", new Vector3(0.3f, 3.25f, -0.45f), new Vector3(0.28f, 0.28f, 0.18f), "KuningRambu");
        }

        kontrol.porosPalang = poros.ToArray();
        kontrol.lampuKiri = lampuKiri.ToArray();
        kontrol.lampuKanan = lampuKanan.ToArray();
        kontrol.cahayaLampu = cahaya.ToArray();
        kontrol.sudutTurun = 0f;
        kontrol.sudutNaik = 82f;

        var bel = new GameObject("SumberBel");
        bel.transform.SetParent(go.transform, false);
        bel.transform.localPosition = new Vector3(4.5f, 3f, -5.9f);
        kontrol.sumberBel = bel.AddComponent<AudioSource>();
        kontrol.sumberBel.spatialBlend = 0.6f;
        kontrol.sumberBel.volume = 0.7f;

        var sirene = new GameObject("SumberSirene");
        sirene.transform.SetParent(go.transform, false);
        sirene.transform.localPosition = new Vector3(7.5f, 3.2f, -7.5f);
        kontrol.sumberSirene = sirene.AddComponent<AudioSource>();
        kontrol.sumberSirene.spatialBlend = 0.6f;
        kontrol.sumberSirene.volume = 0.8f;

        return kontrol;
    }

    static void BuatPosPenjaga(Transform akar)
    {
        var pos = new GameObject("PosPenjaga");
        pos.transform.SetParent(akar, false);
        pos.transform.localPosition = new Vector3(7.5f, 0f, -7.5f);
        pos.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
        var t = pos.transform;

        // lantai + plinth + dinding bevel (plester foto)
        KotakBevel(t, "LantaiPos", new Vector3(0f, 0.08f, 0f), new Vector3(3.9f, 0.16f, 3.5f), "Beton", 0.03f, collider: true);
        KotakBevel(t, "PlinthPos", new Vector3(0f, 0.22f, 0f), new Vector3(3.7f, 0.22f, 3.3f), "AbuGelap", 0.02f);
        KotakBevel(t, "DindingBelakang", new Vector3(0f, 1.55f, 1.55f), new Vector3(3.6f, 2.5f, 0.16f), "DindingPos", 0.03f, collider: true);
        KotakBevel(t, "DindingKiri", new Vector3(-1.72f, 1.55f, 0f), new Vector3(0.16f, 2.5f, 3.2f), "DindingPos", 0.03f, collider: true);
        KotakBevel(t, "DindingKanan", new Vector3(1.72f, 1.55f, 0f), new Vector3(0.16f, 2.5f, 3.2f), "DindingPos", 0.03f, collider: true);
        KotakBevel(t, "DindingDepanA", new Vector3(-1.25f, 1.55f, -1.55f), new Vector3(1.1f, 2.5f, 0.16f), "DindingPos", 0.03f, collider: true);
        KotakBevel(t, "DindingDepanB", new Vector3(1.05f, 1.55f, -1.55f), new Vector3(1.5f, 2.5f, 0.16f), "DindingPos", 0.03f, collider: true);
        KotakBevel(t, "AmbangPintu", new Vector3(-0.25f, 2.55f, -1.55f), new Vector3(0.95f, 0.5f, 0.16f), "DindingPos", 0.02f, collider: true);
        // lis dinding atas (trim)
        Kotak(t, "LisDinding", new Vector3(0f, 2.82f, 0f), new Vector3(3.72f, 0.09f, 3.32f), "Putih");

        // daun pintu biru berpanel + kusen + gagang (terbuka)
        Kotak(t, "KusenPintuKiri", new Vector3(-0.74f, 1.32f, -1.56f), new Vector3(0.08f, 2.24f, 0.20f), "Putih");
        Kotak(t, "KusenPintuKanan", new Vector3(0.24f, 1.32f, -1.56f), new Vector3(0.08f, 2.24f, 0.20f), "Putih");
        var pintu = new GameObject("DaunPintuGrup");
        pintu.transform.SetParent(t, false);
        pintu.transform.localPosition = new Vector3(-0.70f, 0f, -1.60f);
        pintu.transform.localRotation = Quaternion.Euler(0f, 58f, 0f);
        KotakBevel(pintu.transform, "DaunPintu", new Vector3(0.45f, 1.32f, 0f), new Vector3(0.9f, 2.2f, 0.06f), "BiruKAI", 0.015f, collider: true);
        Kotak(pintu.transform, "PanelPintu1", new Vector3(0.45f, 1.72f, 0.045f), new Vector3(0.62f, 0.62f, 0.02f), "BiruKAI");
        Kotak(pintu.transform, "PanelPintu2", new Vector3(0.45f, 0.85f, 0.045f), new Vector3(0.62f, 0.72f, 0.02f), "BiruKAI");
        Bola(pintu.transform, "GagangPintu", new Vector3(0.82f, 1.15f, 0.07f), Vector3.one * 0.07f, "PerakReflektif");

        // jendela berkaca reflektif + kusen lengkap 4 sisi + jeruji tipis
        void Jendela(string nama, Vector3 pusat, float lebar, float rotY)
        {
            var g = new GameObject(nama);
            g.transform.SetParent(t, false);
            g.transform.localPosition = pusat;
            g.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
            Kotak(g.transform, "KacaJendela", Vector3.zero, new Vector3(lebar, 0.92f, 0.04f), "Kaca");
            Kotak(g.transform, "KusenAtas", new Vector3(0f, 0.50f, 0f), new Vector3(lebar + 0.12f, 0.09f, 0.09f), "Putih");
            Kotak(g.transform, "KusenBawah", new Vector3(0f, -0.50f, 0f), new Vector3(lebar + 0.12f, 0.09f, 0.09f), "Putih");
            Kotak(g.transform, "KusenKiriJ", new Vector3(-lebar * 0.5f - 0.02f, 0f, 0f), new Vector3(0.09f, 1.05f, 0.09f), "Putih");
            Kotak(g.transform, "KusenKananJ", new Vector3(lebar * 0.5f + 0.02f, 0f, 0f), new Vector3(0.09f, 1.05f, 0.09f), "Putih");
            Kotak(g.transform, "PalangJendela", new Vector3(0f, 0f, 0.01f), new Vector3(0.05f, 0.92f, 0.05f), "Putih");
            Kotak(g.transform, "AmbangJendela", new Vector3(0f, -0.58f, 0.05f), new Vector3(lebar + 0.2f, 0.06f, 0.16f), "Beton");
        }
        Jendela("JendelaDepan", new Vector3(1.05f, 1.82f, -1.56f), 1.2f, 0f);
        Jendela("JendelaKiri", new Vector3(-1.74f, 1.82f, -0.4f), 1.4f, 90f);
        Jendela("JendelaKanan", new Vector3(1.74f, 1.82f, -0.4f), 1.4f, 90f);

        // atap pelana genteng benar: gable segitiga + 2 bidang + lisplang + bubungan genteng
        SegitigaAtap(t, "GableKiri", new Vector3(-1.72f, 2.80f, 0f), 3.2f, 1.13f, 0.16f, "DindingPos", 90f);
        SegitigaAtap(t, "GableKanan", new Vector3(1.72f, 2.80f, 0f), 3.2f, 1.13f, 0.16f, "DindingPos", 90f);
        float sudutAtap = 30f;
        float panjangBidang = 2.30f;
        var atapA = KotakBevel(t, "AtapA", new Vector3(0f, 3.36f, -0.99f), new Vector3(4.35f, 0.09f, panjangBidang), "AtapPos", 0.02f, skalaUV: 1.6f);
        atapA.transform.localRotation = Quaternion.Euler(-sudutAtap, 0f, 0f);
        var atapB = KotakBevel(t, "AtapB", new Vector3(0f, 3.36f, 0.99f), new Vector3(4.35f, 0.09f, panjangBidang), "AtapPos", 0.02f, skalaUV: 1.6f);
        atapB.transform.localRotation = Quaternion.Euler(sudutAtap, 0f, 0f);
        Kotak(t, "LisplangDepan", new Vector3(0f, 2.80f, -1.98f), new Vector3(4.35f, 0.14f, 0.05f), "Putih");
        Kotak(t, "LisplangBelakang", new Vector3(0f, 2.80f, 1.98f), new Vector3(4.35f, 0.14f, 0.05f), "Putih");
        var bubungan = Silinder(t, "Bubungan", new Vector3(0f, 3.96f, 0f), 0.11f, 4.35f, "AtapPos");
        bubungan.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        Kotak(t, "TalangDepan", new Vector3(0f, 2.72f, -2.02f), new Vector3(4.35f, 0.07f, 0.10f), "AbuGelap");

        KotakBevel(t, "Teras", new Vector3(-0.25f, 0.10f, -2.15f), new Vector3(1.9f, 0.10f, 1.05f), "Beton", 0.02f, collider: true);

        KotakBevel(t, "PapanNamaPos", new Vector3(0f, 2.62f, -1.66f), new Vector3(2.6f, 0.42f, 0.06f), "BiruKAI", 0.015f);
        Teks3D(t, "TeksPos", "POS PENJAGA PJL 12", new Vector3(0f, 2.62f, -1.71f), 0.055f, Color.white, 180f);
        Teks3D(t, "TeksPosBelakang", "POS PENJAGA PJL 12", new Vector3(0f, 2.62f, -1.61f), 0.055f, Color.white, 0f);

        // interior: meja kontrol + panel + kursi + radio + papan jadwal + jam dinding
        KotakBevel(t, "MejaKontrol", new Vector3(0.9f, 0.56f, -1.0f), new Vector3(1.7f, 0.07f, 0.7f), "Kayu", 0.015f, collider: true);
        Kotak(t, "KakiMejaA", new Vector3(0.25f, 0.28f, -1.0f), new Vector3(0.08f, 0.52f, 0.6f), "Kayu");
        Kotak(t, "KakiMejaB", new Vector3(1.55f, 0.28f, -1.0f), new Vector3(0.08f, 0.52f, 0.6f), "Kayu");
        var panel = KotakBevel(t, "PanelKontrol", new Vector3(0.9f, 0.78f, -1.15f), new Vector3(1.3f, 0.36f, 0.08f), "AbuGelap", 0.02f);
        panel.transform.localRotation = Quaternion.Euler(-28f, 0f, 0f);
        Silinder(t, "TombolMerah", new Vector3(0.55f, 0.86f, -1.08f), 0.05f, 0.05f, "Merah");
        Silinder(t, "TombolHijau", new Vector3(0.9f, 0.86f, -1.08f), 0.05f, 0.05f, "Daun2");
        Silinder(t, "TombolKuning", new Vector3(1.25f, 0.86f, -1.08f), 0.05f, 0.05f, "KuningRambu");
        Bola(t, "LampuPanel", new Vector3(0.9f, 1.01f, -1.12f), Vector3.one * 0.09f, "LampuMerah");
        KotakBevel(t, "Radio", new Vector3(-0.9f, 0.68f, 1.2f), new Vector3(0.55f, 0.3f, 0.3f), "Hitam", 0.02f);
        Kotak(t, "MejaRadio", new Vector3(-0.9f, 0.46f, 1.2f), new Vector3(0.9f, 0.06f, 0.5f), "Kayu", collider: true);
        KotakBevel(t, "KursiDudukan", new Vector3(0.9f, 0.50f, -0.35f), new Vector3(0.45f, 0.06f, 0.45f), "Kayu", 0.015f, collider: true);
        Kotak(t, "KursiSandaran", new Vector3(0.9f, 0.80f, -0.14f), new Vector3(0.45f, 0.55f, 0.06f), "Kayu");
        KotakBevel(t, "PapanJadwal", new Vector3(-1.60f, 1.86f, 0.6f), new Vector3(0.06f, 0.95f, 1.35f), "Putih", 0.015f);
        Teks3D(t, "TeksJadwal", "JADWAL KERETA", new Vector3(-1.55f, 2.12f, 0.6f), 0.045f, new Color(0.1f, 0.2f, 0.4f), 270f);
        for (int i = 0; i < 5; i++)
            Kotak(t, "BarisJadwal" + i, new Vector3(-1.55f, 1.88f - i * 0.13f, 0.6f), new Vector3(0.02f, 0.035f, 1.15f), "AbuGelap");
        var jam = Silinder(t, "JamDinding", new Vector3(0.4f, 2.15f, 1.44f), 0.24f, 0.05f, "Putih");
        jam.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Kotak(t, "JarumJam", new Vector3(0.4f, 2.22f, 1.40f), new Vector3(0.03f, 0.15f, 0.01f), "Hitam");
        var jarumMenit = Kotak(t, "JarumMenit", new Vector3(0.47f, 2.15f, 1.40f), new Vector3(0.20f, 0.025f, 0.01f), "Hitam");
        var lampuPos = new GameObject("LampuInteriorPos");
        lampuPos.transform.SetParent(t, false);
        lampuPos.transform.localPosition = new Vector3(0f, 2.45f, 0f);
        var lp = lampuPos.AddComponent<Light>();
        lp.type = LightType.Point;
        lp.color = new Color(1f, 0.85f, 0.6f);
        lp.range = 6f;
        lp.intensity = 0.55f;

        Silinder(t, "TiangBendera", new Vector3(-2.6f, 1.6f, -2.4f), 0.03f, 3.2f, "Putih");
        Kotak(t, "BenderaMerah", new Vector3(-2.25f, 2.95f, -2.4f), new Vector3(0.7f, 0.22f, 0.02f), "Merah");
        Kotak(t, "BenderaPutih", new Vector3(-2.25f, 2.72f, -2.4f), new Vector3(0.7f, 0.22f, 0.02f), "Putih");
    }

    static void BuatRambu(Transform akar)
    {
        // papan peringatan besar dekat pos
        var papan = new GameObject("PapanPeringatan");
        papan.transform.SetParent(akar, false);
        papan.transform.localPosition = new Vector3(5.6f, 0f, -9.5f);
        papan.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        Silinder(papan.transform, "TiangPapanA", new Vector3(-0.8f, 1.1f, 0f), 0.05f, 2.2f, "AbuGelap");
        Silinder(papan.transform, "TiangPapanB", new Vector3(0.8f, 1.1f, 0f), 0.05f, 2.2f, "AbuGelap");
        Kotak(papan.transform, "PapanUtama", new Vector3(0f, 2.1f, 0f), new Vector3(2.6f, 1.0f, 0.06f), "Putih", collider: true);
        Kotak(papan.transform, "BingkaiPapan", new Vector3(0f, 2.1f, 0f), new Vector3(2.7f, 1.1f, 0.04f), "Merah");
        // sisi depan (menghadap lalu lintas selatan) + sisi belakang (menghadap perlintasan)
        Teks3D(papan.transform, "TeksPapan1", "PERLINTASAN", new Vector3(0f, 2.32f, 0.06f), 0.05f, new Color(0.9f, 0.15f, 0.15f), 180f);
        Teks3D(papan.transform, "TeksPapan2", "KERETA API", new Vector3(0f, 1.92f, 0.06f), 0.05f, new Color(0.1f, 0.1f, 0.12f), 180f);
        Teks3D(papan.transform, "TeksPapan1B", "PERLINTASAN", new Vector3(0f, 2.32f, -0.06f), 0.05f, new Color(0.9f, 0.15f, 0.15f), 0f);
        Teks3D(papan.transform, "TeksPapan2B", "KERETA API", new Vector3(0f, 1.92f, -0.06f), 0.05f, new Color(0.1f, 0.1f, 0.12f), 0f);

        // rambu belah ketupat kuning di kedua arah jalan
        foreach (var (pos, rotY) in new (Vector3, float)[]
        {
            (new Vector3(4.6f, 0f, -16f), 180f),
            (new Vector3(-4.6f, 0f, 16f), 0f),
        })
        {
            var rambu = new GameObject("RambuPeringatan");
            rambu.transform.SetParent(akar, false);
            rambu.transform.localPosition = pos;
            rambu.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
            Silinder(rambu.transform, "TiangRambu", new Vector3(0f, 1.4f, 0f), 0.045f, 2.8f, "AbuGelap");
            var ketupat = Kotak(rambu.transform, "KetupatKuning", new Vector3(0f, 2.7f, 0f), new Vector3(0.85f, 0.85f, 0.05f), "KuningRambu");
            ketupat.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            Teks3D(rambu.transform, "TeksRambu", "!", new Vector3(0f, 2.7f, 0.04f), 0.16f, Color.black, 180f);
            Teks3D(rambu.transform, "TeksRambuB", "!", new Vector3(0f, 2.7f, -0.04f), 0.16f, Color.black, 0f);
        }

        // patok kilometer rel
        foreach (float x in new[] { -30f, 30f })
        {
            Kotak(akar, "PatokKM", new Vector3(x, 0.35f, 5.4f), new Vector3(0.25f, 0.7f, 0.25f), "Putih", collider: true);
            Teks3D(akar, "TeksKM", "KM 12", new Vector3(x, 0.45f, 5.25f), 0.05f, Color.black, 0f);
            Teks3D(akar, "TeksKMB", "KM 12", new Vector3(x, 0.45f, 5.55f), 0.05f, Color.black, 180f);
        }
    }

    static void BuatTiangListrik(Transform akar)
    {
        // tiang listrik sepanjang jalan (sisi timur)
        for (float z = -90f; z <= 90f; z += 30f)
        {
            if (Mathf.Abs(z) < 10f) continue;
            Silinder(akar, "TiangListrik", new Vector3(5.8f, 3.5f, z), 0.09f, 7f, "AbuGelap", collider: true);
            Kotak(akar, "PalangTiang", new Vector3(5.8f, 6.6f, z), new Vector3(1.6f, 0.08f, 0.08f), "AbuGelap");
        }
        Kotak(akar, "KabelListrikA", new Vector3(5.2f, 6.6f, 0f), new Vector3(0.03f, 0.03f, 190f), "Hitam");
        Kotak(akar, "KabelListrikB", new Vector3(6.4f, 6.6f, 0f), new Vector3(0.03f, 0.03f, 190f), "Hitam");

        // tiang KRL (listrik aliran atas) sepanjang rel
        for (float x = -105f; x <= 105f; x += 35f)
        {
            if (Mathf.Abs(x) < 8f) continue;
            Silinder(akar, "TiangKRL", new Vector3(x, 3.2f, 5.6f), 0.10f, 6.4f, "AbuGelap", collider: true);
            Kotak(akar, "LenganKRL", new Vector3(x, 5.9f, 2.6f), new Vector3(0.08f, 0.08f, 6.2f), "AbuGelap");
            Kotak(akar, "GantungKRL", new Vector3(x, 5.55f, 0f), new Vector3(0.04f, 0.7f, 0.04f), "AbuGelap");
        }
        Kotak(akar, "KabelKRL", new Vector3(0f, 5.2f, 0f), new Vector3(220f, 0.03f, 0.03f), "Hitam");
    }

    static void BuatPagar(Transform akar)
    {
        var tiang = new List<(Vector3, Vector3, float)>();
        foreach (float z in new[] { -5.9f, 5.9f })
            for (float x = -70f; x <= 70f; x += 3.5f)
            {
                if (Mathf.Abs(x) < 6.5f) continue;
                tiang.Add((new Vector3(x, 0.5f, z), new Vector3(0.09f, 1.0f, 0.09f), 0f));
            }
        GabunganKotak(akar, "TiangPagar", tiang, "Putih");
        foreach (float z in new[] { -5.9f, 5.9f })
            foreach (float tanda in new[] { -1f, 1f })
            {
                float pusat = tanda * (6.5f + 31.75f);
                Kotak(akar, "RelPagarAtas", new Vector3(pusat, 0.85f, z), new Vector3(63.5f, 0.06f, 0.05f), "Putih");
                Kotak(akar, "RelPagarBawah", new Vector3(pusat, 0.45f, z), new Vector3(63.5f, 0.06f, 0.05f), "Putih");
            }
    }

    // LOD sederhana: objek tampil penuh sampai ambang layar, lalu di-cull (hemat GPU).
    static void PasangLOD(GameObject go, float ambangLayar)
    {
        var renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return;
        var lod = go.AddComponent<LODGroup>();
        lod.SetLODs(new[] { new LOD(ambangLayar, renderers) });
        lod.RecalculateBounds();
    }

    static void BuatPohonDanSemak(Transform akar)
    {
        var rnd = new System.Random(2026);
        int pohon = 0;
        for (int i = 0; i < 110 && pohon < 46; i++)
        {
            float x = (float)(rnd.NextDouble() * 220 - 110);
            float z = (float)(rnd.NextDouble() * 220 - 110);
            if (Mathf.Abs(x) < 9f || Mathf.Abs(z) < 9f) continue;
            if (Mathf.Abs(x - 7.5f) < 6f && Mathf.Abs(z + 7.5f) < 6f) continue;
            BuatPohonAlpha(akar, new Vector3(x, 0f, z), 2.6f + (float)rnd.NextDouble() * 2.0f, 1.4f + (float)rnd.NextDouble() * 1.2f, rnd, true);
            pohon++;
        }
        // semak alpha
        for (int i = 0; i < 40; i++)
        {
            float x = (float)(rnd.NextDouble() * 170 - 85);
            float z = (float)(rnd.NextDouble() * 170 - 85);
            if (Mathf.Abs(x) < 6f || Mathf.Abs(z) < 7f) continue;
            if (Mathf.Abs(x - 7.5f) < 5.5f && Mathf.Abs(z + 7.5f) < 5.5f) continue; // jangan di dalam/dekat pos
            BuatSemakAlpha(akar, new Vector3(x, 0f, z), 0.7f + (float)rnd.NextDouble() * 0.8f, rnd);
        }
        BuatRumputBilah(akar, 1100, rnd, false);

        // Vegetasi ekstra: hanya tampil di tier Tinggi/Ultra (diatur GraphicsSettingsManager).
        var ekstra = new GameObject("VegetasiEkstra");
        ekstra.transform.SetParent(akar, false);
        BuatRumputBilah(ekstra.transform, 1600, rnd, true);
        for (int i = 0; i < 16; i++)
        {
            float x = (float)(rnd.NextDouble() * 140 - 70);
            float z = (rnd.Next(2) == 0 ? -1f : 1f) * (10f + (float)rnd.NextDouble() * 30f);
            if (Mathf.Abs(x) < 9f) continue;
            if (Mathf.Abs(x - 7.5f) < 7f && Mathf.Abs(z + 7.5f) < 7f) continue;
            BuatPohonAlpha(ekstra.transform, new Vector3(x, 0f, z), 3.0f + (float)rnd.NextDouble() * 1.8f, 1.6f + (float)rnd.NextDouble(), rnd, true);
        }
        for (int i = 0; i < 30; i++)
        {
            float x = (float)(rnd.NextDouble() * 120 - 60);
            float z = (rnd.Next(2) == 0 ? -1f : 1f) * (8f + (float)rnd.NextDouble() * 18f);
            if (Mathf.Abs(x - 7.5f) < 5.5f && Mathf.Abs(z + 7.5f) < 5.5f) continue;
            BuatSemakAlpha(ekstra.transform, new Vector3(x, 0f, z), 0.8f + (float)rnd.NextDouble() * 0.7f, rnd);
        }
    }

    static void BuatPohonAlpha(Transform induk, Vector3 pos, float tinggi, float radius, System.Random rnd, bool lod)
    {
        var go = new GameObject("Pohon");
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f);
        var t = go.transform;
        // batang meruncing + akar + cabang
        var batang = Silinder(t, "BatangPohon", new Vector3(0f, tinggi * 0.32f, 0f), 0.17f, tinggi * 0.64f, "BatangPohon", collider: true);
        batang.transform.localScale = new Vector3(0.30f, tinggi * 0.32f, 0.30f);
        Silinder(t, "AkarPohon", new Vector3(0f, 0.10f, 0f), 0.30f, 0.22f, "BatangPohon");
        for (int c = 0; c < 3; c++)
        {
            var cabang = Silinder(t, "CabangPohon", new Vector3(0f, tinggi * 0.62f, 0f), 0.055f, tinggi * 0.42f, "BatangPohon");
            cabang.transform.localRotation = Quaternion.Euler(24f + c * 8f, c * 120f, 18f);
            cabang.transform.localPosition = new Vector3(Mathf.Sin(c * 2.1f) * 0.28f, tinggi * 0.66f, Mathf.Cos(c * 2.1f) * 0.28f);
        }
        // inti tajuk gelap (volume + bayangan) dengan tekstur daun foto
        var inti = Bola(t, "IntiTajuk", new Vector3(0f, tinggi, 0f), new Vector3(radius * 1.7f, radius * 1.35f, radius * 1.7f), "DaunFoto");
        inti.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        // kulit tajuk: quad alpha daun bersilang 3 arah + atas
        float lebarQ = radius * 2.3f, tinggiQ = radius * 1.8f;
        for (int q = 0; q < 3; q++)
            QuadDaun(t, "TajukAlpha", new Vector3(0f, tinggi, 0f), lebarQ, tinggiQ, "DaunAlpha", new Vector3(0f, q * 60f, 0f));
        QuadDaun(t, "TajukAtas", new Vector3(0f, tinggi + radius * 0.55f, 0f), lebarQ * 0.9f, lebarQ * 0.9f, "DaunAlpha", new Vector3(90f, 0f, 0f));
        QuadDaun(t, "TajukBawah", new Vector3(radius * 0.35f, tinggi - radius * 0.5f, radius * 0.2f), lebarQ * 0.7f, tinggiQ * 0.7f, "DaunAlpha", new Vector3(0f, 30f, 0f));
        if (lod) PasangLOD(go, 0.012f);
    }

    static void BuatSemakAlpha(Transform induk, Vector3 pos, float radius, System.Random rnd)
    {
        var go = new GameObject("Semak");
        go.transform.SetParent(induk, false);
        go.transform.localPosition = pos;
        var inti = Bola(go.transform, "IntiSemak", new Vector3(0f, radius * 0.55f, 0f), new Vector3(radius * 1.7f, radius * 1.05f, radius * 1.7f), "DaunFoto");
        inti.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        for (int q = 0; q < 3; q++)
            QuadDaun(go.transform, "SemakAlpha", new Vector3(0f, radius * 0.6f, 0f), radius * 2.2f, radius * 1.3f, "DaunAlpha", new Vector3(0f, q * 60f + (float)rnd.NextDouble() * 30f, 0f));
    }

    static void BuatRumputBilah(Transform induk, int jumlah, System.Random rnd, bool rapat)
    {
        var daftar = new List<Matrix4x4>();
        for (int i = 0; i < jumlah; i++)
        {
            float x, z;
            int mode = i % 3;
            if (mode == 0) { x = (float)(rnd.NextDouble() * 190 - 95); z = (rnd.Next(2) == 0 ? -1f : 1f) * (5.0f + (float)rnd.NextDouble() * 2.2f); }
            else if (mode == 1) { z = (float)(rnd.NextDouble() * 190 - 95); x = (rnd.Next(2) == 0 ? -1f : 1f) * (5.8f + (float)rnd.NextDouble() * 2.4f); }
            else { x = (float)(rnd.NextDouble() * 150 - 75); z = (float)(rnd.NextDouble() * 150 - 75); if (Mathf.Abs(x) < 7f || Mathf.Abs(z) < 8f) continue; }
            if (Mathf.Abs(x) < 5f && Mathf.Abs(z) < 6.5f) continue;
            if (Mathf.Abs(x - 7.5f) < 3.2f && Mathf.Abs(z + 7.5f) < 3.2f) continue; // lantai pos
            float h = 0.34f + (float)rnd.NextDouble() * 0.38f;
            float w = 0.55f + (float)rnd.NextDouble() * 0.4f;
            float rot = (float)rnd.NextDouble() * 180f;
            for (int q = 0; q < 2; q++)
            {
                var m = Matrix4x4.TRS(new Vector3(x, h * 0.5f, z), Quaternion.Euler(0f, rot + q * 90f, 0f), new Vector3(w, h, 1f));
                daftar.Add(m);
            }
        }
        GabunganQuad(induk, rapat ? "RumputBilahEkstra" : "RumputBilah", daftar, "RumputBilah");
    }

    static void BuatRumah(Transform akar)
    {
        var rumah = new (Vector3 pos, float rotY, string dinding)[]
        {
            (new Vector3(-16f, 0f, -14f), 90f, "DindingKrem"),
            (new Vector3(-24f, 0f, 12f), -90f, "DindingBiru"),
            (new Vector3(20f, 0f, 16f), 180f, "DindingKrem"),
            (new Vector3(30f, 0f, -18f), 90f, "DindingHijau"),
            (new Vector3(-34f, 0f, -22f), 90f, "DindingMerahMuda"),
            (new Vector3(16f, 0f, 30f), 180f, "DindingBiru"),
            (new Vector3(-14f, 0f, 28f), 0f, "DindingKrem"),
            (new Vector3(38f, 0f, 10f), -90f, "DindingHijau"),
            (new Vector3(-44f, 0f, 4f), 90f, "DindingKrem"),
            (new Vector3(46f, 0f, -26f), 90f, "DindingMerahMuda"),
        };
        foreach (var r in rumah)
        {
            var go = new GameObject("Rumah");
            go.transform.SetParent(akar, false);
            go.transform.localPosition = r.pos;
            go.transform.localRotation = Quaternion.Euler(0f, r.rotY, 0f);
            var t = go.transform;
            KotakBevel(t, "PlinthRumah", new Vector3(0f, 0.14f, 0f), new Vector3(5.2f, 0.28f, 4.6f), "Beton", 0.02f);
            KotakBevel(t, "BadanRumah", new Vector3(0f, 1.72f, 0f), new Vector3(5f, 2.9f, 4.4f), r.dinding, 0.04f, collider: true);
            SegitigaAtap(t, "GableRumahKiri", new Vector3(-2.42f, 3.17f, 0f), 4.4f, 1.28f, 0.18f, r.dinding, 90f);
            SegitigaAtap(t, "GableRumahKanan", new Vector3(2.42f, 3.17f, 0f), 4.4f, 1.28f, 0.18f, r.dinding, 90f);
            var a1 = KotakBevel(t, "AtapRumahA", new Vector3(0f, 3.80f, -1.28f), new Vector3(5.7f, 0.09f, 2.95f), "AtapPos", 0.02f, skalaUV: 1.7f);
            a1.transform.localRotation = Quaternion.Euler(-30f, 0f, 0f);
            var a2 = KotakBevel(t, "AtapRumahB", new Vector3(0f, 3.80f, 1.28f), new Vector3(5.7f, 0.09f, 2.95f), "AtapPos", 0.02f, skalaUV: 1.7f);
            a2.transform.localRotation = Quaternion.Euler(30f, 0f, 0f);
            var bub = Silinder(t, "BubunganRumah", new Vector3(0f, 4.48f, 0f), 0.11f, 5.7f, "AtapPos");
            bub.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            Kotak(t, "LisplangRumahA", new Vector3(0f, 3.12f, -2.55f), new Vector3(5.7f, 0.13f, 0.05f), "Putih");
            Kotak(t, "LisplangRumahB", new Vector3(0f, 3.12f, 2.55f), new Vector3(5.7f, 0.13f, 0.05f), "Putih");
            // pintu berpanel + jendela berkusen
            KotakBevel(t, "PintuRumah", new Vector3(-0.8f, 1.28f, -2.22f), new Vector3(0.95f, 2.1f, 0.07f), "Kayu", 0.015f);
            Kotak(t, "PanelPintuRumah", new Vector3(-0.8f, 1.65f, -2.27f), new Vector3(0.62f, 0.7f, 0.02f), "Kayu");
            Bola(t, "GagangRumah", new Vector3(-0.48f, 1.25f, -2.28f), Vector3.one * 0.06f, "PerakReflektif");
            foreach (float jx in new[] { 1.2f, -1.9f })
            {
                Kotak(t, "JendelaRumah", new Vector3(jx, 1.85f, -2.22f), new Vector3(1.05f, 0.9f, 0.05f), "Kaca");
                Kotak(t, "KusenJRAtas", new Vector3(jx, 2.34f, -2.23f), new Vector3(1.17f, 0.08f, 0.07f), "Putih");
                Kotak(t, "KusenJRBawah", new Vector3(jx, 1.36f, -2.23f), new Vector3(1.17f, 0.08f, 0.07f), "Putih");
                Kotak(t, "KusenJRKiri", new Vector3(jx - 0.56f, 1.85f, -2.23f), new Vector3(0.08f, 1.0f, 0.07f), "Putih");
                Kotak(t, "KusenJRKanan", new Vector3(jx + 0.56f, 1.85f, -2.23f), new Vector3(0.08f, 1.0f, 0.07f), "Putih");
                Kotak(t, "PalangJR", new Vector3(jx, 1.85f, -2.24f), new Vector3(0.05f, 0.9f, 0.05f), "Putih");
            }
            KotakBevel(t, "TerasRumah", new Vector3(0f, 0.16f, -2.85f), new Vector3(3.6f, 0.18f, 1.1f), "Beton", 0.02f, collider: true);
            Silinder(t, "TiangTerasA", new Vector3(-1.6f, 1.35f, -3.25f), 0.06f, 2.4f, "Putih");
            Silinder(t, "TiangTerasB", new Vector3(1.6f, 1.35f, -3.25f), 0.06f, 2.4f, "Putih");
            var atapTeras = KotakBevel(t, "AtapTeras", new Vector3(0f, 2.62f, -2.85f), new Vector3(3.9f, 0.07f, 1.5f), "AtapPos", 0.015f, skalaUV: 1.5f);
            atapTeras.transform.localRotation = Quaternion.Euler(14f, 0f, 0f);
            PasangLOD(go, 0.006f);
        }

        var warung = new GameObject("Warung");
        warung.transform.SetParent(akar, false);
        warung.transform.localPosition = new Vector3(-7.5f, 0f, -12f);
        warung.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        KotakBevel(warung.transform, "BadanWarung", new Vector3(0f, 1.35f, 0f), new Vector3(3.6f, 2.5f, 2.6f), "DindingKrem", 0.04f, collider: true);
        var atapW = KotakBevel(warung.transform, "AtapWarung", new Vector3(0f, 2.78f, -0.3f), new Vector3(4.1f, 0.08f, 3.5f), "AtapPos", 0.02f, skalaUV: 1.7f);
        atapW.transform.localRotation = Quaternion.Euler(10f, 0f, 0f);
        Kotak(warung.transform, "EtalaseWarung", new Vector3(0f, 1.15f, -1.32f), new Vector3(2.6f, 1.0f, 0.05f), "Kaca");
        Kotak(warung.transform, "KusenEtalase", new Vector3(0f, 1.68f, -1.33f), new Vector3(2.7f, 0.07f, 0.07f), "Kayu");
        KotakBevel(warung.transform, "PapanWarung", new Vector3(0f, 2.38f, -1.36f), new Vector3(3.0f, 0.45f, 0.06f), "MerahKAI", 0.015f);
        Teks3D(warung.transform, "TeksWarung", "WARUNG KOPI", new Vector3(0f, 2.38f, -1.41f), 0.06f, Color.white, 180f);
        KotakBevel(warung.transform, "BangkuWarung", new Vector3(0f, 0.35f, -1.9f), new Vector3(2.4f, 0.08f, 0.4f), "Kayu", 0.015f, collider: true);
    }

    static void BuatBukitDanAwan(Transform akar)
    {
        // pegunungan latar bernoise (kabut atmosfer memberi kesan jauh seperti referensi)
        BuatGunung(akar, new Vector3(-150f, -2f, -130f), 95f, 52f, 301);
        BuatGunung(akar, new Vector3(195f, -2f, -195f), 100f, 58f, 302);
        BuatGunung(akar, new Vector3(-70f, -2f, 180f), 120f, 64f, 303);
        BuatGunung(akar, new Vector3(195f, -2f, 215f), 100f, 54f, 304);
        BuatGunung(akar, new Vector3(0f, -2f, -200f), 140f, 68f, 305);
        BuatGunung(akar, new Vector3(-190f, -2f, 40f), 90f, 46f, 306);
        BuatGunung(akar, new Vector3(290f, -2f, 130f), 95f, 50f, 307);

        // awan: pita lembut pada skybox gradien (tanpa quad persegi yang terlihat tepinya)
    }

    // ---------- Kereta CC201 + gerbong ----------
    static TrainController BuatKereta(Transform akar)
    {
        var go = new GameObject("Kereta");
        go.transform.SetParent(akar, false);
        go.transform.localPosition = new Vector3(-190f, 0f, 0f);
        var kontrol = go.AddComponent<TrainController>();
        var roda = new List<Transform>();
        var t = go.transform;

        // --- Lokomotif gaya CC201 (depan +X) ---
        var loko = new GameObject("LokomotifCC201");
        loko.transform.SetParent(t, false);
        var lt = loko.transform;
        KotakBevel(lt, "RangkaLoko", new Vector3(0f, 1.14f, 0f), new Vector3(15.5f, 0.24f, 2.7f), "Hitam", 0.03f);
        Kotak(lt, "SkirtBiru", new Vector3(0f, 1.04f, 0f), new Vector3(15.5f, 0.12f, 2.72f), "BiruKAI");
        // kap mesin panjang (belakang)
        KotakBevel(lt, "KapPanjang", new Vector3(-2.4f, 2.12f, 0f), new Vector3(8.6f, 1.95f, 2.4f), "BodiCC201", 0.06f, skalaUV: 3.2f);
        Kotak(lt, "GarisMerahKap", new Vector3(-2.4f, 2.55f, 1.21f), new Vector3(8.6f, 0.28f, 0.02f), "MerahKAI");
        Kotak(lt, "GarisMerahKap2", new Vector3(-2.4f, 2.55f, -1.21f), new Vector3(8.6f, 0.28f, 0.02f), "MerahKAI");
        Kotak(lt, "KisiRadiator", new Vector3(-5.6f, 2.1f, 1.21f), new Vector3(2.2f, 1.1f, 0.03f), "AbuGelap");
        Kotak(lt, "KisiRadiator2", new Vector3(-5.6f, 2.1f, -1.21f), new Vector3(2.2f, 1.1f, 0.03f), "AbuGelap");
        Silinder(lt, "Knalpot1", new Vector3(-1.5f, 3.2f, 0f), 0.14f, 0.25f, "Hitam");
        Silinder(lt, "Knalpot2", new Vector3(-3.5f, 3.2f, 0f), 0.14f, 0.25f, "Hitam");
        // kabin masinis
        KotakBevel(lt, "Kabin", new Vector3(2.7f, 2.5f, 0f), new Vector3(2.3f, 2.7f, 2.7f), "BodiCC201", 0.05f, skalaUV: 2.4f);
        Kotak(lt, "JendelaKabinDepan", new Vector3(3.86f, 3.15f, 0f), new Vector3(0.03f, 0.75f, 2.1f), "Kaca");
        Kotak(lt, "JendelaKabinSamping", new Vector3(2.7f, 3.15f, 1.36f), new Vector3(1.7f, 0.75f, 0.03f), "Kaca");
        Kotak(lt, "JendelaKabinSamping2", new Vector3(2.7f, 3.15f, -1.36f), new Vector3(1.7f, 0.75f, 0.03f), "Kaca");
        Kotak(lt, "AtapKabin", new Vector3(2.7f, 3.92f, 0f), new Vector3(2.5f, 0.12f, 2.85f), "AbuGelap");
        Kotak(lt, "GarisMerahKabin", new Vector3(2.7f, 2.55f, 1.36f), new Vector3(2.3f, 0.28f, 0.02f), "MerahKAI");
        Kotak(lt, "GarisMerahKabin2", new Vector3(2.7f, 2.55f, -1.36f), new Vector3(2.3f, 0.28f, 0.02f), "MerahKAI");
        Teks3D(lt, "TeksCC201", "CC 201", new Vector3(2.7f, 1.9f, 1.38f), 0.09f, new Color(0.08f, 0.3f, 0.62f), 180f);
        Teks3D(lt, "TeksCC201B", "CC 201", new Vector3(2.7f, 1.9f, -1.38f), 0.09f, new Color(0.08f, 0.3f, 0.62f), 0f);
        // kap pendek (depan)
        KotakBevel(lt, "KapPendek", new Vector3(5.6f, 1.95f, 0f), new Vector3(3.4f, 1.6f, 2.4f), "BodiCC201", 0.06f, skalaUV: 2.2f);
        Kotak(lt, "GarisMerahDepan", new Vector3(5.6f, 2.55f, 1.21f), new Vector3(3.4f, 0.28f, 0.02f), "MerahKAI");
        Kotak(lt, "GarisMerahDepan2", new Vector3(5.6f, 2.55f, -1.21f), new Vector3(3.4f, 0.28f, 0.02f), "MerahKAI");
        Kotak(lt, "LogoDepan", new Vector3(7.32f, 1.95f, 0f), new Vector3(0.03f, 0.6f, 1.1f), "MerahKAI");
        // detail CC201 realistis: pegangan tangan, tangga, kisi, tangki bahan bakar, klakson, wiper
        foreach (float z in new[] { -1.28f, 1.28f })
        {
            var pegangan = Silinder(lt, "PeganganKap", new Vector3(-2.4f, 2.85f, z), 0.025f, 8.4f, "AbuGelap");
            pegangan.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            for (int i = 0; i < 5; i++)
                Silinder(lt, "TiangPegangan", new Vector3(-6.2f + i * 1.9f, 2.62f, z), 0.02f, 0.45f, "AbuGelap");
            var peganganDepan = Silinder(lt, "PeganganDepan", new Vector3(5.6f, 2.75f, z), 0.025f, 3.2f, "AbuGelap");
            peganganDepan.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        }
        var kisi = new List<(Vector3, Vector3, float)>();
        for (int i = 0; i < 7; i++)
        {
            kisi.Add((new Vector3(-5.6f, 1.68f + i * 0.15f, 1.23f), new Vector3(2.1f, 0.05f, 0.02f), 0f));
            kisi.Add((new Vector3(-5.6f, 1.68f + i * 0.15f, -1.23f), new Vector3(2.1f, 0.05f, 0.02f), 0f));
            kisi.Add((new Vector3(0.4f, 1.75f + i * 0.14f, 1.23f), new Vector3(1.6f, 0.05f, 0.02f), 0f));
            kisi.Add((new Vector3(0.4f, 1.75f + i * 0.14f, -1.23f), new Vector3(1.6f, 0.05f, 0.02f), 0f));
        }
        GabunganKotak(lt, "KisiMesin", kisi, "Hitam");
        foreach (float x in new[] { 4.1f, -7.3f })
        {
            Kotak(lt, "TanggaNaik1", new Vector3(x, 0.55f, 1.45f), new Vector3(0.55f, 0.06f, 0.35f), "AbuGelap");
            Kotak(lt, "TanggaNaik2", new Vector3(x, 0.95f, 1.40f), new Vector3(0.55f, 0.06f, 0.30f), "AbuGelap");
            Kotak(lt, "TanggaNaik3", new Vector3(x, 0.55f, -1.45f), new Vector3(0.55f, 0.06f, 0.35f), "AbuGelap");
            Kotak(lt, "TanggaNaik4", new Vector3(x, 0.95f, -1.40f), new Vector3(0.55f, 0.06f, 0.30f), "AbuGelap");
        }
        Kotak(lt, "TangkiBahanBakar", new Vector3(0f, 0.62f, 0f), new Vector3(4.6f, 0.55f, 2.0f), "Hitam");
        Kotak(lt, "KotakBaterai", new Vector3(-4.4f, 0.66f, 0f), new Vector3(1.6f, 0.5f, 2.0f), "AbuGelap");
        Silinder(lt, "KipasAtap1", new Vector3(-2.6f, 3.14f, 0f), 0.55f, 0.08f, "AbuGelap");
        Silinder(lt, "KipasAtap2", new Vector3(-4.6f, 3.14f, 0f), 0.45f, 0.08f, "AbuGelap");
        var klaksonA = Silinder(lt, "KlaksonA", new Vector3(3.4f, 4.05f, 0.25f), 0.06f, 0.5f, "AbuGelap");
        klaksonA.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        var klaksonB = Silinder(lt, "KlaksonB", new Vector3(3.4f, 4.05f, -0.25f), 0.06f, 0.5f, "AbuGelap");
        klaksonB.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        var wiper = Kotak(lt, "WiperKabin", new Vector3(3.88f, 3.05f, 0.5f), new Vector3(0.02f, 0.6f, 0.04f), "Hitam");
        wiper.transform.localRotation = Quaternion.Euler(0f, 0f, 18f);
        Teks3D(lt, "TeksNomorLoko", "CC 201 83", new Vector3(5.6f, 1.55f, 1.23f), 0.05f, new Color(0.1f, 0.1f, 0.12f), 180f);
        Teks3D(lt, "TeksNomorLokoB", "CC 201 83", new Vector3(5.6f, 1.55f, -1.23f), 0.05f, new Color(0.1f, 0.1f, 0.12f), 0f);

        // detail tambahan 1.2: kusen kabin, walkway, coupler, plat nomor, lampu marker, baut panel
        foreach (float z in new[] { -1.37f, 1.37f })
        {
            Kotak(lt, "KusenKabinAtas", new Vector3(2.7f, 3.56f, z), new Vector3(1.85f, 0.08f, 0.04f), "AbuGelap");
            Kotak(lt, "KusenKabinBawah", new Vector3(2.7f, 2.74f, z), new Vector3(1.85f, 0.08f, 0.04f), "AbuGelap");
            Kotak(lt, "Walkway", new Vector3(-0.2f, 1.20f, z * 1.06f), new Vector3(13.5f, 0.05f, 0.30f), "AbuGelap");
            var baut = new List<(Vector3, Vector3, float)>();
            for (int i = 0; i < 16; i++)
                baut.Add((new Vector3(-6.2f + i * 0.52f, 1.38f, z), new Vector3(0.05f, 0.05f, 0.03f), 0f));
            GabunganKotak(lt, "BautPanel", baut, "AbuGelap");
        }
        Kotak(lt, "KusenDepanTengah", new Vector3(3.87f, 3.15f, 0f), new Vector3(0.04f, 0.8f, 0.08f), "AbuGelap");
        KotakBevel(lt, "CouplerDepan", new Vector3(7.95f, 1.0f, 0f), new Vector3(0.55f, 0.28f, 0.34f), "Hitam", 0.03f);
        Kotak(lt, "SelangRem", new Vector3(7.55f, 0.72f, 0.55f), new Vector3(0.08f, 0.5f, 0.08f), "Merah");
        Bola(lt, "LampuMarkerKiri", new Vector3(7.34f, 1.35f, 0.95f), Vector3.one * 0.13f, "LampuMerah");
        Bola(lt, "LampuMarkerKanan", new Vector3(7.34f, 1.35f, -0.95f), Vector3.one * 0.13f, "LampuMerah");
        KotakBevel(lt, "PlatNomorDepan", new Vector3(7.33f, 2.05f, 0f), new Vector3(0.03f, 0.34f, 0.9f), "Hitam", 0.01f);
        Teks3D(lt, "TeksPlatDepan", "CC 201 83", new Vector3(7.36f, 2.05f, 0f), 0.045f, Color.white, 90f);
        Silinder(lt, "Knalpot3", new Vector3(-5.2f, 3.18f, 0f), 0.11f, 0.2f, "Hitam");
        KotakBevel(lt, "KotakPeralatan", new Vector3(1.2f, 0.66f, 0f), new Vector3(1.4f, 0.5f, 2.0f), "AbuGelap", 0.03f);
        // lampu sorot depan
        Bola(lt, "LampuSorotDepan", new Vector3(7.35f, 2.6f, 0f), Vector3.one * 0.3f, "LampuSorot");
        var sorot = new GameObject("SorotKereta");
        sorot.transform.SetParent(lt, false);
        sorot.transform.localPosition = new Vector3(7.4f, 2.6f, 0f);
        sorot.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        var sp = sorot.AddComponent<Light>();
        sp.type = LightType.Spot;
        sp.color = new Color(1f, 0.95f, 0.8f);
        sp.intensity = 2.2f;
        sp.range = 55f;
        sp.spotAngle = 28f;
        // bogie loko (3 gandar)
        BuatBogie(lt, 5.1f, 3, roda);
        BuatBogie(lt, -5.1f, 3, roda);

        // --- Gerbong penumpang x4 ---
        for (int i = 0; i < 4; i++)
        {
            float pusatX = -18.55f - i * 20.8f;
            var gerbong = new GameObject("Gerbong" + (i + 1));
            gerbong.transform.SetParent(t, false);
            gerbong.transform.localPosition = new Vector3(pusatX, 0f, 0f);
            var gt = gerbong.transform;
            KotakBevel(gt, "BadanGerbong", new Vector3(0f, 2.35f, 0f), new Vector3(20f, 2.6f, 2.9f), "PerakGerbong", 0.08f, skalaUV: 6f);
            Kotak(gt, "PitaJendela", new Vector3(0f, 2.95f, 0f), new Vector3(19.2f, 0.85f, 2.94f), "Kaca");
            var tiangJendela = new List<(Vector3, Vector3, float)>();
            for (int j = 0; j <= 12; j++)
            {
                float jx = -8.4f + j * 1.4f;
                tiangJendela.Add((new Vector3(jx, 2.95f, 1.48f), new Vector3(0.09f, 0.85f, 0.03f), 0f));
                tiangJendela.Add((new Vector3(jx, 2.95f, -1.48f), new Vector3(0.09f, 0.85f, 0.03f), 0f));
            }
            GabunganKotak(gt, "TiangJendelaGerbong", tiangJendela, "PerakGerbong");
            Kotak(gt, "GarisBiruGerbong", new Vector3(0f, 2.3f, 1.46f), new Vector3(19.6f, 0.22f, 0.02f), "BiruKAI");
            Kotak(gt, "GarisBiruGerbong2", new Vector3(0f, 2.3f, -1.46f), new Vector3(19.6f, 0.22f, 0.02f), "BiruKAI");
            Kotak(gt, "GarisMerahGerbong", new Vector3(0f, 1.85f, 1.46f), new Vector3(19.6f, 0.14f, 0.02f), "MerahKAI");
            Kotak(gt, "GarisMerahGerbong2", new Vector3(0f, 1.85f, -1.46f), new Vector3(19.6f, 0.14f, 0.02f), "MerahKAI");
            Kotak(gt, "AtapGerbong", new Vector3(0f, 3.72f, 0f), new Vector3(19.6f, 0.14f, 2.7f), "AbuGelap");
            Kotak(gt, "AC1", new Vector3(-5f, 3.88f, 0f), new Vector3(2.2f, 0.18f, 1.6f), "PerakGerbong");
            Kotak(gt, "AC2", new Vector3(5f, 3.88f, 0f), new Vector3(2.2f, 0.18f, 1.6f), "PerakGerbong");
            Kotak(gt, "PintuGerbongA", new Vector3(-9.2f, 2.1f, 1.46f), new Vector3(1.0f, 2.0f, 0.03f), "AbuGelap");
            Kotak(gt, "PintuGerbongB", new Vector3(9.2f, 2.1f, 1.46f), new Vector3(1.0f, 2.0f, 0.03f), "AbuGelap");
            Kotak(gt, "PintuGerbongC", new Vector3(-9.2f, 2.1f, -1.46f), new Vector3(1.0f, 2.0f, 0.03f), "AbuGelap");
            Kotak(gt, "PintuGerbongD", new Vector3(9.2f, 2.1f, -1.46f), new Vector3(1.0f, 2.0f, 0.03f), "AbuGelap");
            Teks3D(gt, "TeksKAI", "KAI", new Vector3(0f, 2.05f, 1.48f), 0.14f, new Color(0.08f, 0.3f, 0.62f), 180f);
            Teks3D(gt, "TeksKAIB", "KAI", new Vector3(0f, 2.05f, -1.48f), 0.14f, new Color(0.08f, 0.3f, 0.62f), 0f);
            BuatBogie(gt, 7.2f, 2, roda);
            BuatBogie(gt, -7.2f, 2, roda);
        }

        kontrol.roda = roda.ToArray();
        kontrol.panjangRangkaian = 100f;
        kontrol.kecepatan = 15f;

        var klakson = new GameObject("SumberKlakson");
        klakson.transform.SetParent(t, false);
        klakson.transform.localPosition = new Vector3(6f, 3f, 0f);
        kontrol.sumberKlakson = klakson.AddComponent<AudioSource>();
        kontrol.sumberKlakson.spatialBlend = 0.5f;
        kontrol.sumberKlakson.volume = 0.9f;

        var deru = new GameObject("SumberDeru");
        deru.transform.SetParent(t, false);
        deru.transform.localPosition = Vector3.zero;
        kontrol.sumberDeru = deru.AddComponent<AudioSource>();
        kontrol.sumberDeru.spatialBlend = 0.3f;
        kontrol.sumberDeru.volume = 0f;

        // kereta tidak statis
        foreach (var tr in go.GetComponentsInChildren<Transform>(true)) tr.gameObject.isStatic = false;
        return kontrol;
    }

    static void BuatBogie(Transform induk, float x, int jumlahGandar, List<Transform> roda)
    {
        var bogie = new GameObject("Bogie");
        bogie.transform.SetParent(induk, false);
        bogie.transform.localPosition = new Vector3(x, 0f, 0f);
        float bentang = jumlahGandar == 3 ? 3.4f : 2.4f;
        Kotak(bogie.transform, "RangkaBogie", new Vector3(0f, 0.78f, 0f), new Vector3(bentang, 0.28f, 2.0f), "Hitam");
        for (int i = 0; i < jumlahGandar; i++)
        {
            float gx = jumlahGandar == 1 ? 0f : -bentang / 2f + 0.4f + i * (bentang - 0.8f) / (jumlahGandar - 1);
            foreach (float z in new[] { -0.5335f, 0.5335f })
            {
                var poros = new GameObject("PorosRoda");
                poros.transform.SetParent(bogie.transform, false);
                // Pusat roda persis di atas pusat kepala rel; dasar roda menyentuh TinggiRelAtas (0,44 + 0,42).
                poros.transform.localPosition = new Vector3(gx, TinggiRelAtas + 0.42f, z);
                // roda: silinder diputar agar sumbunya melintang (Z lokal)
                var rodaGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                rodaGo.name = "Roda";
                rodaGo.transform.SetParent(poros.transform, false);
                rodaGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                rodaGo.transform.localScale = new Vector3(0.84f, 0.06f, 0.84f);
                rodaGo.GetComponent<MeshRenderer>().sharedMaterial = AmbilBahan("RodaBaja");
                Object.DestroyImmediate(rodaGo.GetComponent<CapsuleCollider>());
                // flange (bibir roda) di sisi dalam, menuntun roda tetap di rel
                var flange = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                flange.name = "FlangeRoda";
                flange.transform.SetParent(poros.transform, false);
                flange.transform.localPosition = new Vector3(0f, 0f, z > 0 ? -0.075f : 0.075f);
                flange.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                flange.transform.localScale = new Vector3(0.92f, 0.02f, 0.92f);
                flange.GetComponent<MeshRenderer>().sharedMaterial = AmbilBahan("RodaBaja");
                Object.DestroyImmediate(flange.GetComponent<CapsuleCollider>());
                roda.Add(poros.transform);
            }
            // as roda
            var asRoda = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            asRoda.name = "AsRoda";
            asRoda.transform.SetParent(bogie.transform, false);
            asRoda.transform.localPosition = new Vector3(gx, 0.86f, 0f);
            asRoda.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            asRoda.transform.localScale = new Vector3(0.14f, 0.75f, 0.14f);
            asRoda.GetComponent<MeshRenderer>().sharedMaterial = AmbilBahan("AbuGelap");
            Object.DestroyImmediate(asRoda.GetComponent<CapsuleCollider>());
        }
        // detail bogie: sideframe, pegas, kotak jurnal, balok rem
        foreach (float z in new[] { -0.66f, 0.66f })
        {
            Kotak(bogie.transform, "SideframeBogie", new Vector3(0f, 0.82f, z), new Vector3(bentang, 0.34f, 0.07f), "Hitam");
            for (int i = 0; i < jumlahGandar; i++)
            {
                float gx = jumlahGandar == 1 ? 0f : -bentang / 2f + 0.4f + i * (bentang - 0.8f) / (jumlahGandar - 1);
                Silinder(bogie.transform, "PegasBogie", new Vector3(gx, 0.98f, z), 0.09f, 0.22f, "AbuGelap");
                Kotak(bogie.transform, "KotakJurnal", new Vector3(gx, 0.86f, z), new Vector3(0.24f, 0.24f, 0.10f), "AbuGelap");
            }
        }
        Kotak(bogie.transform, "BalokRem", new Vector3(0f, 0.62f, 0f), new Vector3(bentang * 0.9f, 0.08f, 0.08f), "AbuGelap");
        var bautBogie = new List<(Vector3, Vector3, float)>();
        foreach (float z in new[] { -0.71f, 0.71f })
            for (int i = 0; i < 8; i++)
                bautBogie.Add((new Vector3(-bentang * 0.42f + i * bentang * 0.12f, 0.92f, z), new Vector3(0.06f, 0.06f, 0.04f), 0f));
        GabunganKotak(bogie.transform, "BautBogie", bautBogie, "PerakReflektif");
        Kotak(bogie.transform, "MotorTraksi", new Vector3(0f, 0.80f, 0f), new Vector3(bentang * 0.55f, 0.34f, 0.9f), "Hitam");
    }

    // ---------- Pemain (penjaga) ----------
    static GameObject BuatPemain(Transform akar, out PlayerController kontrol)
    {
        var go = new GameObject("Pemain");
        go.transform.SetParent(akar, false);
        go.transform.localPosition = new Vector3(5.4f, 0.15f, -4.8f);
        go.transform.localRotation = Quaternion.Euler(0f, -48f, 0f);
        var cc = go.AddComponent<CharacterController>();
        cc.height = 1.75f;
        cc.radius = 0.32f;
        cc.center = new Vector3(0f, 0.9f, 0f);
        cc.stepOffset = 0.45f;
        cc.slopeLimit = 50f;

        var badan = new GameObject("BadanVisual");
        badan.transform.SetParent(go.transform, false);
        var bt = badan.transform;

        // torso kapsul proporsi manusia + rompi reflektif KAI
        var torso = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        torso.name = "Torso";
        torso.transform.SetParent(bt, false);
        torso.transform.localPosition = new Vector3(0f, 1.14f, 0f);
        torso.transform.localScale = new Vector3(0.46f, 0.40f, 0.32f);
        torso.GetComponent<MeshRenderer>().sharedMaterial = AmbilBahan("Seragam");
        Object.DestroyImmediate(torso.GetComponent<CapsuleCollider>());
        var rompi = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        rompi.name = "Rompi";
        rompi.transform.SetParent(bt, false);
        rompi.transform.localPosition = new Vector3(0f, 1.16f, 0f);
        rompi.transform.localScale = new Vector3(0.50f, 0.34f, 0.36f);
        rompi.GetComponent<MeshRenderer>().sharedMaterial = AmbilBahan("Rompi");
        Object.DestroyImmediate(rompi.GetComponent<CapsuleCollider>());
        foreach (float y in new[] { 1.26f, 1.04f })
        {
            var garisR = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            garisR.name = "GarisReflektif";
            garisR.transform.SetParent(bt, false);
            garisR.transform.localPosition = new Vector3(0f, y, 0f);
            garisR.transform.localScale = new Vector3(0.51f, 0.028f, 0.37f);
            garisR.GetComponent<MeshRenderer>().sharedMaterial = AmbilBahan("PerakReflektif");
            Object.DestroyImmediate(garisR.GetComponent<CapsuleCollider>());
        }
        Kotak(bt, "KerahSeragam", new Vector3(0f, 1.50f, 0.10f), new Vector3(0.20f, 0.07f, 0.05f), "Seragam");
        Kotak(bt, "IkatPinggang", new Vector3(0f, 0.94f, 0f), new Vector3(0.44f, 0.07f, 0.32f), "Hitam");

        // leher + kepala proporsi natural + topi petugas
        Silinder(bt, "Leher", new Vector3(0f, 1.52f, 0f), 0.055f, 0.12f, "Kulit");
        var kepala = Bola(bt, "Kepala", new Vector3(0f, 1.66f, 0f), new Vector3(0.27f, 0.33f, 0.29f), "Kulit");
        Bola(bt, "Hidung", new Vector3(0f, 1.64f, 0.145f), Vector3.one * 0.045f, "Kulit");
        Bola(bt, "TelingaKiri", new Vector3(-0.135f, 1.66f, 0f), Vector3.one * 0.05f, "Kulit");
        Bola(bt, "TelingaKanan", new Vector3(0.135f, 1.66f, 0f), Vector3.one * 0.05f, "Kulit");
        var topi = Bola(bt, "Topi", new Vector3(0f, 1.78f, 0f), new Vector3(0.30f, 0.16f, 0.32f), "Seragam");
        Kotak(bt, "BrimTopi", new Vector3(0f, 1.74f, 0.20f), new Vector3(0.26f, 0.025f, 0.17f), "Hitam");
        Kotak(bt, "PitaTopi", new Vector3(0f, 1.72f, 0f), new Vector3(0.31f, 0.045f, 0.33f), "MerahKAI");

        // lengan & kaki kapsul (poros bahu/pinggul, animasi jalan tetap)
        Transform BuatAnggota(string nama, Vector3 porosPos, float radius, float panjang, string bahan)
        {
            var poros = new GameObject(nama + "Poros");
            poros.transform.SetParent(bt, false);
            poros.transform.localPosition = porosPos;
            var kapsul = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            kapsul.name = nama;
            kapsul.transform.SetParent(poros.transform, false);
            kapsul.transform.localPosition = new Vector3(0f, -panjang * 0.5f, 0f);
            kapsul.transform.localScale = new Vector3(radius * 2f, panjang * 0.5f, radius * 2f);
            kapsul.GetComponent<MeshRenderer>().sharedMaterial = AmbilBahan(bahan);
            Object.DestroyImmediate(kapsul.GetComponent<CapsuleCollider>());
            return poros.transform;
        }
        var lenganKiri = BuatAnggota("LenganKiri", new Vector3(-0.29f, 1.40f, 0f), 0.055f, 0.58f, "Seragam");
        var lenganKanan = BuatAnggota("LenganKanan", new Vector3(0.29f, 1.40f, 0f), 0.055f, 0.58f, "Seragam");
        Bola(lenganKiri, "TanganKiri", new Vector3(0f, -0.62f, 0f), new Vector3(0.09f, 0.13f, 0.09f), "Kulit");
        Bola(lenganKanan, "TanganKanan", new Vector3(0f, -0.62f, 0f), new Vector3(0.09f, 0.13f, 0.09f), "Kulit");
        var kakiKiri = BuatAnggota("KakiKiri", new Vector3(-0.12f, 0.90f, 0f), 0.07f, 0.82f, "Seragam");
        var kakiKanan = BuatAnggota("KakiKanan", new Vector3(0.12f, 0.90f, 0f), 0.07f, 0.82f, "Seragam");
        KotakBevel(kakiKiri, "SepatuKiri", new Vector3(0f, -0.86f, 0.05f), new Vector3(0.15f, 0.09f, 0.30f), "Sepatu", 0.03f);
        KotakBevel(kakiKanan, "SepatuKanan", new Vector3(0f, -0.86f, 0.05f), new Vector3(0.15f, 0.09f, 0.30f), "Sepatu", 0.03f);

        kontrol = go.AddComponent<PlayerController>();
        kontrol.lenganKiri = lenganKiri;
        kontrol.lenganKanan = lenganKanan;
        kontrol.kakiKiri = kakiKiri;
        kontrol.kakiKanan = kakiKanan;
        kontrol.badanVisual = bt;

        foreach (var tr in go.GetComponentsInChildren<Transform>(true)) tr.gameObject.isStatic = false;
        return go;
    }
}
