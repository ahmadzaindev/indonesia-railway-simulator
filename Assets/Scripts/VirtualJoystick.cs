// VirtualJoystick.cs — Joystick sentuh melayang untuk berjalan (Tahap 1).
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform latar;
    public RectTransform gagang;
    public float radius = 90f;

    public Vector2 Nilai { get; private set; }
    bool aktif;
    int pointerId = -1;
    Vector2 pusat;

    void Awake()
    {
        if (latar == null) latar = GetComponent<RectTransform>();
        pusat = latar.anchoredPosition;
    }

    public void OnPointerDown(PointerEventData e)
    {
        aktif = true;
        pointerId = e.pointerId;
        OnDrag(e);
    }

    public void OnDrag(PointerEventData e)
    {
        if (!aktif || e.pointerId != pointerId) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            latar.parent as RectTransform, e.position, e.pressEventCamera, out Vector2 lokal);
        Vector2 delta = lokal - pusat;
        if (delta.magnitude > radius) delta = delta.normalized * radius;
        gagang.anchoredPosition = delta;
        Nilai = delta / radius;
    }

    public void OnPointerUp(PointerEventData e)
    {
        if (e.pointerId != pointerId) return;
        aktif = false;
        pointerId = -1;
        Nilai = Vector2.zero;
        gagang.anchoredPosition = Vector2.zero;
    }
}
