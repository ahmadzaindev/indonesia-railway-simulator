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
