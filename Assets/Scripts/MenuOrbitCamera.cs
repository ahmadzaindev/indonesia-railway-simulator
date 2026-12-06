// MenuOrbitCamera.cs — Kamera menu utama: melayang pelan mengelilingi perlintasan.
using UnityEngine;

public class MenuOrbitCamera : MonoBehaviour
{
    public Vector3 pusat = new Vector3(0f, 1.5f, 0f);
    public float radius = 26f;
    public float tinggi = 9f;
    public float kecepatan = 4.5f; // derajat/detik

    float sudut = 35f;

    void LateUpdate()
    {
        sudut += kecepatan * Time.deltaTime;
        float rad = sudut * Mathf.Deg2Rad;
        transform.position = pusat + new Vector3(Mathf.Sin(rad) * radius, tinggi, Mathf.Cos(rad) * radius);
        transform.LookAt(pusat);
    }
}
