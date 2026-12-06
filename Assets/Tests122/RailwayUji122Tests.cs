// RailwayUji122Tests.cs — Uji PlayMode 1.2.2: kontrol manual palang+sirene (pencet objek),
// dua mode gerak, duduk, bersih-bersih, kendaraan, jadwal 5 menit + peringatan dini,
// stasiun 9 jalur, NPC, malam & hujan, mati lampu + genset, bendera merah, laporan.
// Tipe game diakses via refleksi (pola Tests121).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class RailwayUji122Tests
{
    static object fitur, jadwal, kendaraan, perlintasan, pemain, dunia, npc;

    static Type Tipe(string nama)
    {
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            var t = asm.GetType(nama);
            if (t != null) return t;
        }
        return null;
    }

    static object Komponen(string namaTipe)
    {
        var t = Tipe(namaTipe);
        if (t == null) return null;
        return UnityEngine.Object.FindFirstObjectByType(t);
    }

    static object Baca(object obj, string nama)
    {
        var t = obj is Type tipe ? tipe : obj.GetType();
        var p = t.GetProperty(nama, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
        if (p != null) return p.GetValue(obj);
        var f = t.GetField(nama, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
        if (f != null) return f.GetValue(obj);
        return null;
    }

    static void Tulis(object obj, string nama, object nilai)
    {
        var t = obj.GetType();
        var p = t.GetProperty(nama, BindingFlags.Public | BindingFlags.Instance);
        if (p != null && p.CanWrite) { p.SetValue(obj, nilai); return; }
        var f = t.GetField(nama, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        f?.SetValue(obj, nilai);
    }

    static object Panggil(object obj, string nama, params object[] argumen)
    {
        var m = obj.GetType().GetMethod(nama, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
        Assert.IsNotNull(m, "Metode " + nama + " ada");
        return m.Invoke(obj, argumen);
    }

    static object PanggilStatis(Type tipe, string nama, params object[] argumen)
    {
        var m = tipe.GetMethod(nama, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
        Assert.IsNotNull(m, "Metode statis " + nama + " ada");
        return m.Invoke(null, argumen);
    }

    static IEnumerator Tunggu(float detik)
    {
        float akhir = Time.realtimeSinceStartup + detik;
        while (Time.realtimeSinceStartup < akhir) yield return null;
    }

    static IEnumerator TungguSampai(Func<bool> syarat, float batasDetik, string pesan)
    {
        float akhir = Time.realtimeSinceStartup + batasDetik;
        while (!syarat() && Time.realtimeSinceStartup < akhir) yield return null;
        Assert.IsTrue(syarat(), pesan);
    }

    static IEnumerator MuatGameplay()
    {
        SceneManager.LoadScene("Gameplay");
        yield return Tunggu(1.5f);
        fitur = Komponen("Fitur122");
        Assert.IsNotNull(fitur, "Fitur122 terpasang di Gameplay");
        jadwal = Baca(fitur, "Jadwal");
        kendaraan = Baca(fitur, "Kendaraan");
        dunia = Baca(fitur, "Dunia");
        npc = Baca(fitur, "Npc");
        perlintasan = Komponen("CrossingController");
        pemain = Komponen("PlayerController");
        Assert.IsNotNull(jadwal, "JadwalKereta122 ada");
        Assert.IsNotNull(perlintasan, "CrossingController ada");
        Assert.IsNotNull(pemain, "PlayerController ada");
    }

    [UnityTest]
    public IEnumerator Uji122_KontrolManual_Dan_FiturBaru()
    {
#if UNITY_EDITOR
        Assert.AreEqual("1.2.2", PlayerSettings.bundleVersion, "bundleVersion 1.2.2");
        Assert.AreEqual(5, PlayerSettings.Android.bundleVersionCode, "versionCode 5");
#endif
        yield return MuatGameplay();

        // --- Jadwal: interval 5 menit, rotasi 3 jenis, peringatan dini 300 dtk ---
        Assert.AreEqual(300f, (float)Baca(jadwal, "IntervalJadwal"), "Interval perlintasan 300 dtk (5 menit)");
        var rotasi = (string[])Baca(jadwal, "RotasiJenis");
        Assert.AreEqual(new[] { "CC201", "KRL", "Babaranjang", "KRL" }, rotasi, "Rotasi CC201-KRL-Babaranjang-KRL");
        var rangkaian = (IDictionary)Baca(jadwal, "rangkaian");
        Assert.IsFalse((bool)Baca(rangkaian["Babaranjang"], "BerhentiStasiun"), "Babaranjang tidak berhenti di stasiun");
        Assert.IsTrue((bool)Baca(rangkaian["KRL"], "BerhentiStasiun"), "KRL berhenti di stasiun");
        Assert.IsTrue((bool)Baca(rangkaian["CC201"], "BerhentiStasiun"), "CC201 berhenti di stasiun");

        // --- AuditRel semua rangkaian: deviasi 0,0000 m ---
        string audit = (string)Panggil(jadwal, "AuditRelSemua");
        StringAssert.Contains("devZmaks=0.0000", audit, "AuditRel deviasi Z 0,0000 m: " + audit);

        // --- Palang manual via pencet objek ---
        Assert.AreEqual("TERBUKA", (string)Baca(perlintasan, "NamaStatus"), "Palang awal terbuka");
        Panggil(fitur, "PencetObjek", "palang");
        yield return Tunggu(0.5f);
        Assert.AreEqual("MENURUN", (string)Baca(perlintasan, "NamaStatus"), "Pencet palang: status MENURUN");
        yield return TungguSampai(() => (bool)Baca(perlintasan, "TertutupPenuh"), 6f, "Palang tertutup penuh ±3 dtk");
        var tuas = (Transform)Baca(dunia, "TuasPalang");
        Assert.IsTrue(Mathf.Abs(tuas.localRotation.eulerAngles.x) > 5f, "Saklar panel pos sinkron (tuas miring ON)");

        // --- NPC menunggu saat palang tertutup, menyeberang saat aman ---
        Panggil(npc, "PaksaSpawnPejalanDekatPerlintasan");
        yield return TungguSampai(() => (bool)Baca(npc, "AdaPejalanMenunggu"), 8f, "NPC menunggu di tepi perlintasan saat palang tertutup");
        Panggil(fitur, "PencetObjek", "palang");
        yield return TungguSampai(() => (bool)Baca(perlintasan, "TerbukaPenuh"), 6f, "Palang terbuka penuh");
        Panggil(jadwal, "PaksaAman");
        yield return TungguSampai(() => (bool)Panggil(npc, "PejalanMenyeberang"), 10f, "NPC menyeberang saat aman");

        // --- Sirene: mode saklar & tahan ---
        Panggil(fitur, "AturSireneMode", true);
        Panggil(fitur, "PencetObjek", "sirene");
        yield return Tunggu(0.3f);
        Assert.IsTrue((bool)Baca(fitur, "SireneManualAktif"), "Sirene saklar ON");
        Panggil(fitur, "PencetObjek", "sirene");
        yield return Tunggu(0.3f);
        Assert.IsFalse((bool)Baca(fitur, "SireneManualAktif"), "Sirene saklar OFF");
        Panggil(fitur, "AturSireneMode", false);
        Panggil(fitur, "PencetObjek", "sirene");
        yield return Tunggu(0.3f);
        Assert.IsTrue((bool)Baca(fitur, "SireneManualAktif"), "Sirene tahan: bunyi saat ditekan");
        Panggil(fitur, "LepasObjek", "sirene");
        yield return Tunggu(0.3f);
        Assert.IsFalse((bool)Baca(fitur, "SireneManualAktif"), "Sirene tahan: berhenti saat dilepas");

        // --- Dua mode gerak ---
        Panggil(fitur, "AturModeGerak", true);
        Assert.IsTrue((bool)Baca(pemain, "ModeTombolArah"), "Mode Tombol Arah aktif");
        var pemainT = ((Component)pemain).transform;
        pemainT.position = new Vector3(-14f, 1.2f, -16f);
        Physics.SyncTransforms();
        yield return Tunggu(0.3f);
        Vector3 posAwal = pemainT.position;
        var dpad = (System.Collections.Generic.Dictionary<string, bool>)Baca(fitur, "dpadDitekan");
        Assert.IsNotNull(dpad, "Kamus status D-pad ada");
        dpad["maju"] = true;
        yield return Tunggu(1.2f);
        Assert.Greater(Vector3.Distance(posAwal, pemainT.position), 0.5f, "D-pad MAJU menggerakkan pemain");
        dpad["maju"] = false;
        Panggil(fitur, "AturModeGerak", false);
        Assert.IsFalse((bool)Baca(pemain, "ModeTombolArah"), "Kembali ke mode Joystick");

        // --- Duduk / berdiri ---
        Panggil(fitur, "PencetObjek", "bangku:1");
        yield return Tunggu(0.3f);
        Assert.IsTrue((bool)Baca(pemain, "Duduk"), "Pencet bangku: pemain duduk");
        Panggil(fitur, "PencetObjek", "bangku:1");
        yield return Tunggu(0.3f);
        Assert.IsFalse((bool)Baca(pemain, "Duduk"), "Pencet bangku lagi: berdiri");

        // --- Bersih-bersih kotoran (tanpa skor) ---
        var kotoran = (IList)Baca(dunia, "Kotoran");
        var kotoran0 = (GameObject)Baca(kotoran[0], "Item1");
        Assert.IsTrue(kotoran0.activeSelf, "Kotoran 0 tampil sebelum dibersihkan");
        Panggil(fitur, "PencetObjek", "kotoran:0");
        yield return TungguSampai(() => !kotoran0.activeSelf, 5f, "Kotoran hilang setelah dibersihkan ±2 dtk");

        // --- Kendaraan berhenti saat palang tertutup ---
        Panggil(kendaraan, "PaksaSpawnSatu");
        Panggil(fitur, "PencetObjek", "palang");
        yield return TungguSampai(() => (bool)Baca(perlintasan, "TertutupPenuh"), 6f, "Palang tertutup untuk uji kendaraan");
        yield return TungguSampai(() => !(bool)Baca(kendaraan, "AdaKendaraanDiPerlintasan"), 10f, "Perlintasan bebas kendaraan");
        yield return Tunggu(3f);
        Assert.IsFalse((bool)Baca(kendaraan, "AdaKendaraanDiPerlintasan"), "Kendaraan tidak memasuki perlintasan saat palang tertutup");
        Panggil(fitur, "PencetObjek", "palang");
        yield return TungguSampai(() => (bool)Baca(perlintasan, "TerbukaPenuh"), 6f, "Palang dibuka lagi");

        // --- Kereta penumpang: masuk stasiun, berhenti, melintas; peringatan & tanda ---
        Panggil(jadwal, "PaksaSpawnBerikutnya");
        yield return TungguSampai(() => (bool)Baca(jadwal, "AdaKeretaAktif"), 5f, "Kereta aktif ter-spawn");
        yield return TungguSampai(() => (bool)Baca(jadwal, "KeretaSedangBerhentiStasiun"), 90f, "Kereta penumpang berhenti di Stasiun Zain");
        var laporan = (IReadOnlyList<string>)Baca(fitur, "Laporan");
        bool adaMasuk = false;
        foreach (var baris in laporan) if (baris.Contains("masuk Jalur")) adaMasuk = true;
        Assert.IsTrue(adaMasuk, "Laporan mencatat kereta masuk jalur stasiun");
        Panggil(jadwal, "PaksaEtaPeringatan");
        yield return TungguSampai(() => (bool)Baca(jadwal, "PeringatanAktif"), 4f, "Peringatan aktif pada jendela 20 dtk");
        bool tandaPernahAktif = false;
        float akhirTanda = Time.realtimeSinceStartup + 3f;
        while (Time.realtimeSinceStartup < akhirTanda)
        {
            if ((bool)Baca(fitur, "TandaAktif")) tandaPernahAktif = true;
            yield return null;
        }
        Assert.IsTrue(tandaPernahAktif, "Tanda fisik KERETA DATANG menyala pada jendela kedatangan");
        yield return TungguSampai(() =>
        {
            foreach (var baris in (IReadOnlyList<string>)Baca(fitur, "Laporan"))
                if (baris.Contains("melintas perlintasan")) return true;
            return false;
        }, 60f, "Kereta melintas perlintasan & tercatat di laporan");
        bool adaKetepatan = false;
        foreach (var baris in (IReadOnlyList<string>)Baca(fitur, "Laporan"))
            if (baris.Contains("Palang tertutup tepat waktu") || baris.Contains("Palang terlambat ditutup")) adaKetepatan = true;
        Assert.IsTrue(adaKetepatan, "Laporan mencatat ketepatan palang (tanpa skor)");

        // --- Mode malam & hujan ---
        var waktuHari = Tipe("WaktuHariManager");
        PanggilStatis(waktuHari, "PilihMode", 2);
        yield return Tunggu(0.5f);
        Assert.IsTrue((bool)Baca(waktuHari, "MalamAktif"), "Mode Malam aktif");
        Assert.IsTrue((bool)Baca(fitur, "LampuPeronNyala"), "Lampu peron menyala di malam hari");
        Panggil(fitur, "AturHujan", true);
        yield return Tunggu(0.5f);
        Assert.IsTrue((bool)Baca(fitur, "PartikelHujanAktif"), "Partikel hujan aktif");
        Assert.Greater((float)Baca(fitur, "VolumeHujan"), 0f, "Suara hujan berbunyi");
        Panggil(fitur, "AturHujan", false);

        // --- Mati lampu & genset ---
        Panggil(fitur, "PaksaMatiLampu");
        yield return Tunggu(0.5f);
        Assert.IsTrue((bool)Baca(fitur, "MatiLampu"), "Mati lampu terjadi");
        Assert.IsFalse((bool)Baca(fitur, "LampuPeronNyala"), "Lampu peron padam saat mati lampu");
        bool adaNotifLampu = false;
        foreach (var baris in (IReadOnlyList<string>)Baca(fitur, "Laporan"))
            if (baris.Contains("Mati lampu")) adaNotifLampu = true;
        Assert.IsTrue(adaNotifLampu, "Laporan mencatat mati lampu");
        Panggil(fitur, "PencetObjek", "genset");
        yield return Tunggu(2f);
        Assert.IsTrue((bool)Baca(fitur, "GensetMenyala"), "Genset menyala setelah dipencet");
        Assert.IsTrue((bool)Baca(fitur, "LampuPeronNyala"), "Listrik pulih: lampu peron menyala lagi");

        // --- Bendera merah darurat ---
        Panggil(fitur, "PencetObjek", "bendera");
        yield return Tunggu(0.3f);
        Assert.AreEqual(1, (int)Baca(fitur, "StatusBendera"), "Bendera dipegang");
        Panggil(fitur, "PencetObjek", "bendera");
        yield return Tunggu(0.3f);
        Assert.AreEqual(2, (int)Baca(fitur, "StatusBendera"), "Bendera dikibaskan");
        Assert.IsTrue((bool)Baca(jadwal, "BerhentiDaruratAktif"), "Kibasan bendera mengaktifkan berhenti darurat");
        Panggil(fitur, "PencetObjek", "bendera");
        yield return Tunggu(0.3f);
        Assert.IsFalse((bool)Baca(jadwal, "BerhentiDaruratAktif"), "Bendera diturunkan: kereta jalan lagi");

        // pulihkan waktu senja
        PanggilStatis(waktuHari, "PilihMode", 1);
    }

    static void AmbilFotoRT(Camera kamera, string path)
    {
        int w = 1280, h = 720;
        var rt = new RenderTexture(w, h, 24);
        kamera.targetTexture = rt;
        kamera.Render();
        kamera.Render();
        kamera.targetTexture = null;
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        RenderTexture.active = null;
        System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.Destroy(tex);
        UnityEngine.Object.Destroy(rt);
    }

    [UnityTest]
    public IEnumerator RenderGambaran122()
    {
        yield return MuatGameplay();
        string folder = System.IO.Path.Combine(Application.dataPath, "..", "render-check");
        System.IO.Directory.CreateDirectory(folder);
        Screen.SetResolution(1280, 720, false);
        var waktuHari = Tipe("WaktuHariManager");
        var kamera = Camera.main;
        var kontrolKamera = Komponen("CameraController");
        if (kontrolKamera != null) ((Behaviour)kontrolKamera).enabled = false;

        // kereta parkir & aktif untuk suasana stasiun
        Panggil(jadwal, "PaksaSpawnBerikutnya");
        yield return Tunggu(2f);

        // 1) Stasiun 9 jalur dari sudut lebar (siang agar jelas)
        PanggilStatis(waktuHari, "PilihMode", 0);
        kamera.transform.position = new Vector3(138f, 7f, -34f);
        kamera.transform.LookAt(new Vector3(176f, 1f, 6f));
        yield return Tunggu(0.6f);
        AmbilFotoRT(kamera, System.IO.Path.Combine(folder, "Gambaran-122-Stasiun9Jalur.png"));
        yield return Tunggu(0.4f);
        PanggilStatis(waktuHari, "PilihMode", 1);

        // 2) Rel rapi dari dekat
        kamera.transform.position = new Vector3(16f, 1.1f, 3.4f);
        kamera.transform.LookAt(new Vector3(44f, 0.35f, 0f));
        yield return Tunggu(0.6f);
        AmbilFotoRT(kamera, System.IO.Path.Combine(folder, "Gambaran-122-RelRapi.png"));
        yield return Tunggu(0.4f);

        // 3) Interior pos: panel saklar + bendera
        kamera.transform.position = new Vector3(7.2f, 1.55f, -7.7f);
        kamera.transform.LookAt(new Vector3(8.5f, 1.4f, -6.08f));
        yield return Tunggu(0.6f);
        AmbilFotoRT(kamera, System.IO.Path.Combine(folder, "Gambaran-122-PosPanel.png"));
        yield return Tunggu(0.4f);

        // 4) Malam + hujan, tanda menyala
        PanggilStatis(waktuHari, "PilihMode", 2);
        Panggil(fitur, "AturHujan", true);
        Panggil(jadwal, "PaksaEtaPeringatan");
        kamera.transform.position = new Vector3(17f, 3.2f, -17f);
        kamera.transform.LookAt(new Vector3(2f, 1.8f, -2f));
        yield return Tunggu(1.2f);
        AmbilFotoRT(kamera, System.IO.Path.Combine(folder, "Gambaran-122-MalamHujan.png"));
        yield return Tunggu(0.4f);

        Panggil(fitur, "AturHujan", false);
        PanggilStatis(waktuHari, "PilihMode", 1);
        Assert.IsTrue(System.IO.File.Exists(System.IO.Path.Combine(folder, "Gambaran-122-Stasiun9Jalur.png")), "Render stasiun tersimpan");
        Assert.IsTrue(System.IO.File.Exists(System.IO.Path.Combine(folder, "Gambaran-122-RelRapi.png")), "Render rel tersimpan");
        Assert.IsTrue(System.IO.File.Exists(System.IO.Path.Combine(folder, "Gambaran-122-PosPanel.png")), "Render pos tersimpan");
        Assert.IsTrue(System.IO.File.Exists(System.IO.Path.Combine(folder, "Gambaran-122-MalamHujan.png")), "Render malam hujan tersimpan");
    }
}
