using UnityEngine;

public class VRBodyFollow : MonoBehaviour
{
    [Header("Target References")]
    public Transform vrHead; // Tarik Main Camera ke sini

    [Header("Settings")]
    public float heightOffset = -1.6f; // Menurunkan badan sedikit di bawah mata agar pas

    void LateUpdate()
    {
        if (vrHead == null) return;

        // 1. Membuat posisi badan selalu mengikuti koordinat X dan Z kamera (posisi horizontal)
        transform.position = new Vector3(vrHead.position.x, vrHead.position.y + heightOffset, vrHead.position.z);

        // 2. Membuat badan berputar hanya pada sumbu Y (menoleh horizontal mengikuti kepala)
        // Kita kunci sumbu X dan Z agar badan tidak ikut miring saat kepala mendongak/menunduk
        transform.rotation = Quaternion.Euler(0, vrHead.eulerAngles.y, 0);
    }
}