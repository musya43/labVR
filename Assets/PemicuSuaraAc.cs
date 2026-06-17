using UnityEngine;

public class PemicuSuaraAC : MonoBehaviour
{
    // Kolom untuk memasukkan objek Suara_Ac nanti
    public AudioSource audioAC;

    // Fungsi ini otomatis jalan kalau pemain masuk ke area Box Collider (Trigger)
    private void OnTriggerEnter(Collider other)
    {
        // Mengecek apakah yang lewat adalah kamera VR / pemain
        if (other.CompareTag("MainCamera") || other.gameObject.name.Contains("XR") || other.gameObject.name.Contains("Player"))
        {
            // Jika suara AC belum bunyi, kita bunyikan
            if (audioAC != null && !audioAC.isPlaying)
            {
                audioAC.Play();
                Debug.Log("Pintu dilewati, AC otomatis menyala!");
            }
        }
    }
}