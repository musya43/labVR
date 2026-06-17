using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class VREquipmentTrigger : MonoBehaviour
{
    [Header("Referensi APD")]
    [Tooltip("Target APD yang menempel di tubuh (bisa dimasukkan lebih dari 1 objek, misal tangan kanan & kiri)")]
    [SerializeField] private GameObject[] apdDiTubuh;

    [Tooltip("Objek APD ini sendiri yang ada di meja/lemari (Parent dari sarung tangan meja)")]
    [SerializeField] private GameObject apdDiMejaLemari;

    [Header("Pengaturan Tambahan (Opsional)")]
    [SerializeField] private AudioSource equipAudio;

    private XRBaseInteractable interactable;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();

        if (interactable != null)
        {
            interactable.selectEntered.AddListener(OnEquipAPD);
        }
        else
        {
            Debug.LogError($"[APD System] XR Interactable tidak ditemukan di {gameObject.name}.");
        }

        // Pengaman awal: Sembunyikan semua APD di tubuh yang terdaftar saat game dimulai
        if (apdDiTubuh != null)
        {
            foreach (GameObject apd in apdDiTubuh)
            {
                if (apd != null && apd.activeSelf)
                {
                    apd.SetActive(false);
                }
            }
        }
    }

    private void OnDestroy()
    {
        if (interactable != null)
        {
            interactable.selectEntered.RemoveListener(OnEquipAPD);
        }
    }

    private void OnEquipAPD(SelectEnterEventArgs args)
    {
        // 1. Tampilkan SEMUA APD yang terdaftar di tubuh (looping kanan & kiri)
        if (apdDiTubuh != null)
        {
            foreach (GameObject apd in apdDiTubuh)
            {
                if (apd != null)
                {
                    apd.SetActive(true);
                }
            }
            Debug.Log($"[APD System] Berhasil mengenakan APD ke tubuh.");
        }

        // 2. Mainkan efek suara
        if (equipAudio != null)
        {
            equipAudio.Play();
        }

        // 3. Sembunyikan Parent Sarung Tangan yang ada di meja
        if (apdDiMejaLemari != null)
        {
            apdDiMejaLemari.SetActive(false);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}