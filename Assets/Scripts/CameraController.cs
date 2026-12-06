// CameraController.cs — Kamera First Person / Third Person, lihat sekeliling dengan seret layar.
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraController : MonoBehaviour
{
    public Transform target;             // pemain
    public PlayerController pemain;
    public bool modePertama;             // true = First Person
    public float sensitivitas = 0.22f;
    public float jarakTP = 4.4f;
    public float tinggiTP = 1.7f;
    public float tinggiFP = 1.62f;

    float yaw = 135f;
    float pitch = 8f;
    Camera cam;

    public bool ModePertama => modePertama;

    void Awake() { cam = GetComponent<Camera>(); }

    void Start() { TerapkanMode(); }

    public void GantiMode()
    {
        modePertama = !modePertama;
        TerapkanMode();
    }

    void TerapkanMode()
    {
        if (pemain != null) pemain.AturBadanTerlihat(!modePertama);
        if (cam != null) cam.nearClipPlane = modePertama ? 0.08f : 0.3f;
    }

    void Update()
    {
        BacaSeret();
    }

    void LateUpdate()
    {
        if (target == null) return;
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        float turunDuduk = (pemain != null && pemain.Duduk) ? 0.45f : 0f; // 1.2.2: mata lebih rendah saat duduk
        if (modePertama)
        {
            transform.position = target.position + Vector3.up * (tinggiFP - turunDuduk);
            transform.rotation = rot;
        }
        else
        {
            Vector3 fokus = target.position + Vector3.up * (tinggiTP - turunDuduk);
            Vector3 offset = rot * new Vector3(0f, 0f, -jarakTP);
            Vector3 tujuan = fokus + offset;
            // cegah kamera menembus tanah
            if (tujuan.y < 0.35f) tujuan.y = 0.35f;
            transform.position = Vector3.Lerp(transform.position, tujuan, 18f * Time.deltaTime);
            transform.LookAt(fokus + rot * Vector3.forward * 2f);
        }
    }

    void BacaSeret()
    {
        // Sentuh: seret di paruh kanan layar (bukan di atas tombol UI)
        for (int i = 0; i < Input.touchCount; i++)
        {
            var t = Input.GetTouch(i);
            if (t.phase != TouchPhase.Moved) continue;
            if (t.position.x < Screen.width * 0.35f) continue;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(t.fingerId)) continue;
            yaw += t.deltaPosition.x * sensitivitas;
            pitch = Mathf.Clamp(pitch - t.deltaPosition.y * sensitivitas, -55f, 65f);
        }
        // Mouse (editor): tahan klik kiri di area bukan UI
        if (Input.GetMouseButton(0) && Input.touchCount == 0)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
            if (Input.mousePosition.x < Screen.width * 0.35f) return;
            yaw += Input.GetAxis("Mouse X") * 3.2f;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * 3.2f, -55f, 65f);
        }
    }
}
