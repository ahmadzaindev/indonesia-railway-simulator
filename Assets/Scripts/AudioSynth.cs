// AudioSynth.cs — Suara prosedural Tahap 1 (bel perlintasan, sirene, klakson, deru kereta).
// Semua klip dibuat dari gelombang sinus/noise agar APK mandiri tanpa berkas audio eksternal.
using UnityEngine;

public static class AudioSynth
{
    const int SampleRate = 44100;

    static AudioClip BuatKlip(string nama, float[] data)
    {
        var clip = AudioClip.Create(nama, data.Length, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    // Bel perlintasan: dua pukulan logam bergantian, loop 1 detik.
    public static AudioClip BelPerlintasan()
    {
        int n = SampleRate;
        var d = new float[n];
        for (int pukulan = 0; pukulan < 2; pukulan++)
        {
            float freq = pukulan == 0 ? 1568f : 1319f;
            int mulai = pukulan * (SampleRate / 2);
            int panjang = SampleRate / 2;
            for (int i = 0; i < panjang; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Exp(-t * 14f);
                float v = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.55f
                        + Mathf.Sin(2f * Mathf.PI * freq * 2.76f * t) * 0.22f
                        + Mathf.Sin(2f * Mathf.PI * freq * 5.4f * t) * 0.08f;
                d[mulai + i] += v * env;
            }
        }
        return BuatKlip("BelPerlintasan", d);
    }

    // Sirene PJL: dua nada bergantian 650/960 Hz, loop 1,2 detik.
    public static AudioClip Sirene()
    {
        int n = (int)(SampleRate * 1.2f);
        var d = new float[n];
        int setengah = n / 2;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float freq = i < setengah ? 650f : 960f;
            // fade halus di sambungan nada agar tidak klik
            float lokal = (i % setengah) / (float)setengah;
            float env = Mathf.Min(1f, Mathf.Min(lokal, 1f - lokal) * 14f);
            d[i] = (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.5f
                  + Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.12f) * env;
        }
        return BuatKlip("SirenePJL", d);
    }

    // Klakson lokomotif: dua nada (Bb3 + Eb4) 1,6 detik dengan serangan lembut.
    public static AudioClip Klakson()
    {
        int n = (int)(SampleRate * 1.6f);
        var d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float env = Mathf.Min(1f, t * 18f) * Mathf.Min(1f, (1.6f - t) * 6f);
            float v = Mathf.Sin(2f * Mathf.PI * 233f * t) * 0.42f
                    + Mathf.Sin(2f * Mathf.PI * 311f * t) * 0.42f
                    + Mathf.Sin(2f * Mathf.PI * 466f * t) * 0.10f;
            d[i] = v * env;
        }
        return BuatKlip("KlaksonLokomotif", d);
    }

    // Deru roda kereta: noise cokelat terfilter sederhana + ketukan sambungan rel, loop 2 detik.
    public static AudioClip DeruKereta()
    {
        int n = SampleRate * 2;
        var d = new float[n];
        var rnd = new System.Random(42);
        float low = 0f;
        for (int i = 0; i < n; i++)
        {
            float white = (float)(rnd.NextDouble() * 2.0 - 1.0);
            low += (white - low) * 0.08f;
            float t = i / (float)SampleRate;
            float ketuk = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(2f * Mathf.PI * 2.2f * t)), 8f) * 0.25f;
            d[i] = low * 1.6f + ketuk * (float)(rnd.NextDouble() * 2.0 - 1.0) * 0.4f;
        }
        // samarkan ujung loop
        int fade = SampleRate / 10;
        for (int i = 0; i < fade; i++)
        {
            float a = i / (float)fade;
            d[i] = d[i] * a + d[n - fade + i] * (1f - a);
        }
        return BuatKlip("DeruKereta", d);
    }

    // 1.2.2 — Mesin diesel berat Babaranjang (CC205): dengung rendah + pulsa silinder, loop 2 detik.
    public static AudioClip DieselBerat()
    {
        int n = SampleRate * 2;
        var d = new float[n];
        var rnd = new System.Random(7);
        float low = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float white = (float)(rnd.NextDouble() * 2.0 - 1.0);
            low += (white - low) * 0.05f;
            float pulsa = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(2f * Mathf.PI * 11f * t)), 3f);
            float v = Mathf.Sin(2f * Mathf.PI * 52f * t) * 0.34f
                    + Mathf.Sin(2f * Mathf.PI * 78f * t) * 0.20f
                    + Mathf.Sin(2f * Mathf.PI * 104f * t) * 0.10f;
            d[i] = v * (0.55f + 0.45f * pulsa) + low * 0.9f;
        }
        int fade = SampleRate / 10;
        for (int i = 0; i < fade; i++)
        {
            float a = i / (float)fade;
            d[i] = d[i] * a + d[n - fade + i] * (1f - a);
        }
        return BuatKlip("DieselBeratCC205", d);
    }

    // 1.2.2 — Motor listrik KRL: dengung halus naik-turun + desis halus, loop 2 detik.
    public static AudioClip MotorListrik()
    {
        int n = SampleRate * 2;
        var d = new float[n];
        var rnd = new System.Random(11);
        float low = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float white = (float)(rnd.NextDouble() * 2.0 - 1.0);
            low += (white - low) * 0.02f;
            float sapuan = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 0.25f * t);
            float f = 320f + 140f * sapuan;
            d[i] = Mathf.Sin(2f * Mathf.PI * f * t) * 0.10f
                 + Mathf.Sin(2f * Mathf.PI * f * 2f * t) * 0.04f
                 + low * 0.35f;
        }
        int fade = SampleRate / 10;
        for (int i = 0; i < fade; i++)
        {
            float a = i / (float)fade;
            d[i] = d[i] * a + d[n - fade + i] * (1f - a);
        }
        return BuatKlip("MotorListrikKRL", d);
    }

    // 1.2.2 — Klakson KRL: dua nada lebih tinggi (E5 + G#5), 1,1 detik.
    public static AudioClip KlaksonKRL()
    {
        int n = (int)(SampleRate * 1.1f);
        var d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float env = Mathf.Min(1f, t * 22f) * Mathf.Min(1f, (1.1f - t) * 7f);
            d[i] = (Mathf.Sin(2f * Mathf.PI * 659f * t) * 0.34f
                  + Mathf.Sin(2f * Mathf.PI * 831f * t) * 0.30f) * env;
        }
        return BuatKlip("KlaksonKRL", d);
    }

    // 1.2.2 — Bel berangkat stasiun: tiga denting pendek.
    public static AudioClip BelBerangkat()
    {
        int n = (int)(SampleRate * 1.5f);
        var d = new float[n];
        for (int k = 0; k < 3; k++)
        {
            int mulai = (int)(k * 0.45f * SampleRate);
            int panjang = (int)(0.4f * SampleRate);
            for (int i = 0; i < panjang && mulai + i < n; i++)
            {
                float t = i / (float)SampleRate;
                d[mulai + i] += Mathf.Sin(2f * Mathf.PI * 1175f * t) * Mathf.Exp(-t * 9f) * 0.4f;
            }
        }
        return BuatKlip("BelBerangkat", d);
    }

    // 1.2.2 — Suara menyapu: gesekan noise berirama 2 detik.
    public static AudioClip Sapu()
    {
        int n = SampleRate * 2;
        var d = new float[n];
        var rnd = new System.Random(23);
        float low = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float white = (float)(rnd.NextDouble() * 2.0 - 1.0);
            low += (white - low) * 0.25f;
            float irama = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(2f * Mathf.PI * 1.1f * t)), 2f);
            d[i] = low * irama * 0.55f;
        }
        return BuatKlip("Sapu", d);
    }

    // 1.2.2 — Suara hujan: noise terfilter berlapis + tetesan acak, loop 3 detik.
    public static AudioClip Hujan()
    {
        int n = SampleRate * 3;
        var d = new float[n];
        var rnd = new System.Random(31);
        float low = 0f, mid = 0f;
        for (int i = 0; i < n; i++)
        {
            float white = (float)(rnd.NextDouble() * 2.0 - 1.0);
            low += (white - low) * 0.06f;
            mid += (white - mid) * 0.30f;
            d[i] = low * 0.55f + (mid - low) * 0.30f;
        }
        // tetesan: ledakan noise sangat pendek tersebar
        for (int k = 0; k < 260; k++)
        {
            int mulai = rnd.Next(0, n - 400);
            for (int i = 0; i < 300; i++)
            {
                float env = Mathf.Exp(-i / 45f);
                d[mulai + i] += (float)(rnd.NextDouble() * 2.0 - 1.0) * env * 0.16f;
            }
        }
        int fade = SampleRate / 8;
        for (int i = 0; i < fade; i++)
        {
            float a = i / (float)fade;
            d[i] = d[i] * a + d[n - fade + i] * (1f - a);
        }
        return BuatKlip("Hujan", d);
    }

    // Mesin genset: dengung diesel kecil berdenyut (loop 2 dtk).
    public static AudioClip Genset()
    {
        int n = SampleRate * 2;
        var d = new float[n];
        var rnd = new System.Random(77);
        float noise = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float denyut = 0.72f + 0.28f * Mathf.Sin(2f * Mathf.PI * 25f * t);
            noise = noise * 0.82f + (float)(rnd.NextDouble() * 2.0 - 1.0) * 0.18f;
            float v = Mathf.Sin(2f * Mathf.PI * 50f * t) * 0.30f
                    + Mathf.Sin(2f * Mathf.PI * 100f * t) * 0.16f
                    + Mathf.Sin(2f * Mathf.PI * 150f * t) * 0.07f
                    + noise * 0.20f;
            d[i] = v * denyut * 0.8f;
        }
        int fade = SampleRate / 10;
        for (int i = 0; i < fade; i++)
        {
            float a = i / (float)fade;
            d[i] = d[i] * a + d[n - fade + i] * (1f - a);
        }
        return BuatKlip("Genset", d);
    }

    // Bunyi listrik padam: dengung menurun + klik akhir.
    public static AudioClip ListrikPadam()
    {
        int n = (int)(SampleRate * 0.9f);
        var d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float f = Mathf.Lerp(120f, 38f, t / 0.9f);
            float env = Mathf.Exp(-t * 3.2f);
            d[i] = (Mathf.Sin(2f * Mathf.PI * f * t) * 0.4f + Mathf.Sin(2f * Mathf.PI * f * 2f * t) * 0.15f) * env;
            if (t > 0.78f) d[i] += Mathf.Sin(2f * Mathf.PI * 240f * t) * Mathf.Exp(-(t - 0.78f) * 60f) * 0.3f;
        }
        return BuatKlip("ListrikPadam", d);
    }

    // Klik tombol UI.
    public static AudioClip Klik()
    {
        int n = (int)(SampleRate * 0.07f);
        var d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            d[i] = Mathf.Sin(2f * Mathf.PI * 880f * t) * Mathf.Exp(-t * 60f) * 0.5f;
        }
        return BuatKlip("KlikUI", d);
    }
}
