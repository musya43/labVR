using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BookInteractable : MonoBehaviour
{
    [Header("UI Panel Settings")]
    [SerializeField] private GameObject infoPanel; // Tarik panel UI kamu ke sini

    [Header("XR Settings")]
    [SerializeField] private XRBaseInteractable interactable;

    private void Awake()
    {
        if (interactable == null)
        {
            interactable = GetComponent<XRBaseInteractable>();
        }

        // Pastikan panel dalam posisi tertutup saat game dimulai
        if (infoPanel != null)
        {
            infoPanel.SetActive(false);
        }

        // Daftarkan event interaksi XR
        if (interactable != null)
        {
            // Menggunakan selectEntered (saat digrab) atau activated (saat trigger ditekan pas dipegang)
            // Di sini kita pakai 'activated' (pemicu tombol trigger controller)
            interactable.activated.AddListener(OnBookActivated);
        }
    }

    private void OnDestroy()
    {
        if (interactable != null)
        {
            interactable.activated.RemoveListener(OnBookActivated);
        }
    }

    private void OnBookActivated(ActivateEventArgs args)
    {
        if (infoPanel != null)
        {
            // Logika Toggle: Jika panel aktif maka tutup, jika mati maka buka
            bool isPanelActive = infoPanel.activeSelf;
            infoPanel.SetActive(!isPanelActive);

            Debug.Log($"Buku diinteraksi! Status Panel: {!isPanelActive}");
        }
    }
}