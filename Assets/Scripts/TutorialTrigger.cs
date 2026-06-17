using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    [Header("Referensi Manager")]
    public TutorialManager tutorialManager;

    [Header("Pengaturan Tag")]
    public string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        // Cek apakah yang masuk ke area pintu adalah pemain
        if (other.CompareTag(playerTag))
        {
            Debug.Log("Pemain menyentuh pintu keluar! Pindah ke game utama...");

            if (tutorialManager != null)
            {
                // KITA UBAH DISINI: Memanggil fungsi pindah scene langsung
                tutorialManager.NextTutorial();
            }

            Destroy(gameObject);
        }
    }
}