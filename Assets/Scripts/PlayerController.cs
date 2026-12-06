// PlayerController.cs — Karakter penjaga perlintasan: berjalan dengan joystick/WASD,
// animasi ayun lengan-kaki sederhana, gravitasi, batas area dunia.
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public VirtualJoystick joystick;
    public Transform kameraRig;          // untuk arah gerak relatif kamera
    public float kecepatanJalan = 3.2f;
    public float kecepatanLari = 5.5f;
    public float gravitasi = -18f;
    public float batasDunia = 95f;

    public Transform lenganKiri, lenganKanan, kakiKiri, kakiKanan;
    public Transform badanVisual;

    CharacterController cc;
    float kecepatanVertikal;
    float faseLangkah;
    public bool SedangBergerak { get; private set; }

    void Awake() { cc = GetComponent<CharacterController>(); }

    void Update()
    {
        Vector2 input = Vector2.zero;
        if (joystick != null) input = joystick.Nilai;
        // cadangan keyboard (editor / pengujian)
        float kx = Input.GetAxisRaw("Horizontal");
        float kz = Input.GetAxisRaw("Vertical");
        if (Mathf.Abs(kx) > 0.01f || Mathf.Abs(kz) > 0.01f) input = new Vector2(kx, kz);
        if (input.magnitude > 1f) input.Normalize();

        bool lari = Input.GetKey(KeyCode.LeftShift) || input.magnitude > 0.92f;
        float kecepatan = lari ? kecepatanLari : kecepatanJalan;

        Vector3 arah = Vector3.zero;
        if (input.magnitude > 0.05f)
        {
            float yawKamera = kameraRig != null ? kameraRig.eulerAngles.y : 0f;
            Vector3 maju = Quaternion.Euler(0f, yawKamera, 0f) * Vector3.forward;
            Vector3 kanan = Quaternion.Euler(0f, yawKamera, 0f) * Vector3.right;
            arah = (kanan * input.x + maju * input.y).normalized;

            Quaternion targetRot = Quaternion.LookRotation(arah);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 12f * Time.deltaTime);
        }

        SedangBergerak = input.magnitude > 0.05f;

        if (cc.isGrounded && kecepatanVertikal < 0f) kecepatanVertikal = -2f;
        kecepatanVertikal += gravitasi * Time.deltaTime;

        Vector3 gerak = arah * kecepatan * Mathf.Clamp01(input.magnitude + 0.15f);
        gerak.y = kecepatanVertikal;
        cc.Move(gerak * Time.deltaTime);

        // batas area bermain
        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, -batasDunia, batasDunia);
        p.z = Mathf.Clamp(p.z, -batasDunia, batasDunia);
        transform.position = p;

        AnimasiLangkah(input.magnitude);
    }

    void AnimasiLangkah(float kekuatan)
    {
        if (SedangBergerak) faseLangkah += Time.deltaTime * (4f + kekuatan * 5f);
        float ayun = SedangBergerak ? Mathf.Sin(faseLangkah) * 32f * Mathf.Clamp01(kekuatan + 0.3f) : 0f;
        if (lenganKiri) lenganKiri.localRotation = Quaternion.Euler(ayun, 0f, 6f);
        if (lenganKanan) lenganKanan.localRotation = Quaternion.Euler(-ayun, 0f, -6f);
        if (kakiKiri) kakiKiri.localRotation = Quaternion.Euler(-ayun, 0f, 0f);
        if (kakiKanan) kakiKanan.localRotation = Quaternion.Euler(ayun, 0f, 0f);
        if (badanVisual)
        {
            float bob = SedangBergerak ? Mathf.Abs(Mathf.Sin(faseLangkah)) * 0.045f : 0f;
            badanVisual.localPosition = new Vector3(0f, bob, 0f);
        }
    }

    public void AturBadanTerlihat(bool terlihat)
    {
        if (badanVisual == null) return;
        foreach (var r in badanVisual.GetComponentsInChildren<Renderer>(true))
            r.enabled = terlihat;
    }
}
