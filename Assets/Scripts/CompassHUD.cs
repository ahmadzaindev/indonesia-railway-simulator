// CompassHUD.cs — Kompas sederhana di HUD (arah mata angin mengikuti arah kamera).
using UnityEngine;
using UnityEngine.UI;

public class CompassHUD : MonoBehaviour
{
    public Transform kamera;
    public RectTransform strip;   // teks pita arah yang digeser
    public Text teksArah;         // label arah saat ini, mis. "U 45°"
    public float lebarPer360 = 1440f;

    static readonly string[] NamaArah = { "U", "TL", "T", "TG", "S", "BD", "B", "BL" };

    void LateUpdate()
    {
        if (kamera == null) return;
        float yaw = kamera.eulerAngles.y;
        if (strip != null)
        {
            float x = -yaw / 360f * lebarPer360;
            strip.anchoredPosition = new Vector2(x, strip.anchoredPosition.y);
        }
        if (teksArah != null)
        {
            int idx = Mathf.RoundToInt(yaw / 45f) % 8;
            teksArah.text = NamaArah[idx] + "  " + Mathf.RoundToInt(yaw) + "°";
        }
    }
}
