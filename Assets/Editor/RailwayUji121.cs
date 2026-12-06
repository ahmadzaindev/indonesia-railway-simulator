// RailwayUji121.cs — Uji host perbaikan 1.2.1 (PlayMode batchmode):
// Gameplay scene pertama, tombol jeda/menu berfungsi, MULAI GAME memuat Gameplay.
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class RailwayUji121
{
    static int langkah;
    static int frame;
    static bool gagal;
    static string catatan = "";

    public static void Jalankan()
    {
        var scenes = EditorBuildSettings.scenes;
        Cek(scenes.Length >= 2 && scenes[0].path.EndsWith("Gameplay.unity"), "Gameplay adalah scene pertama (langsung masuk game)");
        Cek(scenes.Length >= 2 && scenes[1].path.EndsWith("MainMenu.unity"), "MainMenu scene kedua");
        Cek(PlayerSettings.bundleVersion == "1.2.1", "bundleVersion 1.2.1");
        Cek(PlayerSettings.Android.bundleVersionCode == 4, "versionCode 4");

        EditorSceneManager.OpenScene("Assets/Scenes/Gameplay.unity");
        langkah = 0;
        frame = 0;
        EditorApplication.update += Putaran;
        EditorApplication.EnterPlaymode();
    }

    static void Cek(bool ok, string nama)
    {
        Debug.Log("[UJI121] " + (ok ? "PASS" : "FAIL") + " — " + nama);
        catatan += (ok ? "PASS" : "FAIL") + " — " + nama + "\n";
        if (!ok) gagal = true;
    }

    static GameObject Cari(string nama)
    {
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.gameObject.name == nama) return t.gameObject;
        return null;
    }

    static Button Tombol(string nama)
    {
        var go = Cari(nama);
        return go != null ? go.GetComponent<Button>() : null;
    }

    static void Putaran()
    {
        if (!EditorApplication.isPlaying) return;
        frame++;
        if (frame > 3000) { Selesai(false, "timeout"); return; }

        switch (langkah)
        {
            case 0:
                if (frame < 15) return;
                Cek(SceneManager.GetActiveScene().name == "Gameplay", "PlayMode mulai di Gameplay");
                Cek(Object.FindFirstObjectByType<EventSystem>() != null, "EventSystem ada di Gameplay");
                Cek(Cari("JedaOverlay121") != null, "Menu jeda runtime terbangun");
                var btnJeda = Tombol("TombolJeda");
                Cek(btnJeda != null, "TombolJeda ditemukan");
                if (btnJeda != null) btnJeda.onClick.Invoke();
                langkah = 1; frame = 0;
                break;
            case 1:
                if (frame < 5) return;
                var overlay = Cari("JedaOverlay121");
                Cek(overlay != null && overlay.activeInHierarchy, "Tombol JEDA membuka menu jeda");
                Cek(Mathf.Approximately(Time.timeScale, 0f), "Jeda menghentikan waktu (timeScale 0)");
                var btnGrafis = Tombol("JedaGrafis121");
                if (btnGrafis != null) btnGrafis.onClick.Invoke();
                langkah = 2; frame = 0;
                break;
            case 2:
                if (frame < 5) return;
                var panelGrafis = Cari("JedaGrafisPanel121");
                Cek(panelGrafis != null && panelGrafis.activeInHierarchy, "Menu jeda: PENGATURAN GRAFIS terbuka");
                var btnUltra = Tombol("JedaPresetUltra121");
                if (btnUltra != null) btnUltra.onClick.Invoke();
                Cek(GraphicsSettingsManager.PresetTersimpan == 3, "Preset Ultra tersimpan dari menu jeda");
                var btnSedang = Tombol("JedaPresetSedang121");
                if (btnSedang != null) btnSedang.onClick.Invoke();
                Cek(GraphicsSettingsManager.PresetTersimpan == 1, "Preset Sedang dikembalikan");
                var btnTutup = Tombol("JedaTutupGrafis121");
                if (btnTutup != null) btnTutup.onClick.Invoke();
                langkah = 3; frame = 0;
                break;
            case 3:
                if (frame < 5) return;
                var utama = Cari("JedaUtama121");
                Cek(utama != null && utama.activeInHierarchy, "TUTUP kembali ke menu jeda utama");
                var btnLanjut = Tombol("JedaLanjut121");
                if (btnLanjut != null) btnLanjut.onClick.Invoke();
                langkah = 4; frame = 0;
                break;
            case 4:
                if (frame < 5) return;
                var overlay2 = Cari("JedaOverlay121");
                Cek(overlay2 != null && !overlay2.activeInHierarchy, "LANJUTKAN menutup menu jeda");
                Cek(Mathf.Approximately(Time.timeScale, 1f), "LANJUTKAN menjalankan waktu lagi");
                var btnMenu = Tombol("TombolMenu");
                Cek(btnMenu != null, "TombolMenu (MENU) ditemukan");
                if (btnMenu != null) btnMenu.onClick.Invoke();
                langkah = 5; frame = 0;
                break;
            case 5:
                if (SceneManager.GetActiveScene().name != "MainMenu") return;
                if (frame < 10) return;
                Cek(true, "Tombol MENU memuat MainMenu");
                Cek(Object.FindFirstObjectByType<EventSystem>() != null, "EventSystem ada di MainMenu");
                var btnGrafisMenu = Tombol("TombolGrafis");
                if (btnGrafisMenu != null) btnGrafisMenu.onClick.Invoke();
                langkah = 6; frame = 0;
                break;
            case 6:
                if (frame < 5) return;
                var pg = Cari("PanelGrafis");
                Cek(pg != null && pg.activeInHierarchy, "Menu utama: PENGATURAN GRAFIS terbuka");
                var btnTutupMenu = Tombol("TutupGrafis");
                if (btnTutupMenu != null) btnTutupMenu.onClick.Invoke();
                langkah = 7; frame = 0;
                break;
            case 7:
                if (frame < 5) return;
                var pg2 = Cari("PanelGrafis");
                Cek(pg2 != null && !pg2.activeInHierarchy, "Menu utama: TUTUP menutup panel grafis");
                var btnMulai = Tombol("TombolMulai");
                Cek(btnMulai != null, "TombolMulai ditemukan");
                if (btnMulai != null) btnMulai.onClick.Invoke();
                langkah = 8; frame = 0;
                break;
            case 8:
                if (SceneManager.GetActiveScene().name != "Gameplay") return;
                Cek(true, "MULAI GAME memuat Gameplay");
                Selesai(!gagal, "semua langkah selesai");
                break;
        }
    }

    static void Selesai(bool ok, string alasan)
    {
        EditorApplication.update -= Putaran;
        catatan += (ok ? "HASIL: LULUS" : "HASIL: GAGAL") + " (" + alasan + ")\n";
        File.WriteAllText("uji121-hasil.txt", catatan);
        Debug.Log("[UJI121] " + (ok ? "LULUS" : "GAGAL") + " — " + alasan);
        EditorApplication.ExitPlaymode();
        EditorApplication.Exit(ok ? 0 : 1);
    }
}
