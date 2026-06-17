using UnityEngine;

public class ObjectResetter : MonoBehaviour
{
    [System.Serializable]
    public class BeakerData
    {
        public GameObject beakerObject;
        [HideInInspector] public Vector3 originalPosition;
        [HideInInspector] public Quaternion originalRotation;
        [HideInInspector] public Rigidbody rb;
    }

    [Header("Daftar 15 Beaker Kecil")]
    public BeakerData[] allBeakers;

    [Header("Beaker Besar (Receiver)")]
    [Tooltip("Masukkan objek BeakerReceiver ke sini")]
    public BeakerReceiver beakerReceiverObject;

    private Vector3 receiverOrigPos;
    private Quaternion receiverOrigRot;
    private Rigidbody receiverRb;

    void Start()
    {
        // Catat posisi awal 15 beaker kecil
        foreach (var beaker in allBeakers)
        {
            if (beaker.beakerObject != null)
            {
                beaker.originalPosition = beaker.beakerObject.transform.position;
                beaker.originalRotation = beaker.beakerObject.transform.rotation;
                beaker.rb = beaker.beakerObject.GetComponent<Rigidbody>();
            }
        }

        // Catat posisi awal Beaker Besar
        if (beakerReceiverObject != null)
        {
            receiverOrigPos = beakerReceiverObject.transform.position;
            receiverOrigRot = beakerReceiverObject.transform.rotation;
            receiverRb = beakerReceiverObject.GetComponent<Rigidbody>();
        }
    }

    // Fungsi yang dipanggil oleh On Click () Button
    public void ResetAllBeakers()
    {
        // 1. Reset 15 Beaker Kecil beserta isinya
        foreach (var beaker in allBeakers)
        {
            if (beaker.beakerObject == null) continue;

            // Lepas dari genggaman VR
            var interactable = beaker.beakerObject.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            if (interactable != null && interactable.isSelected)
            {
                interactable.enabled = false;
                interactable.enabled = true;
            }

            beaker.beakerObject.transform.position = beaker.originalPosition;
            beaker.beakerObject.transform.rotation = beaker.originalRotation;

            if (beaker.rb != null)
            {
                beaker.rb.linearVelocity = Vector3.zero;
                beaker.rb.angularVelocity = Vector3.zero;
            }

            // Nyalakan kembali air di dalam beaker kecil
            foreach (Transform child in beaker.beakerObject.transform)
            {
                child.gameObject.SetActive(true);
            }
        }

        // 2. Reset Beaker Besar (Receiver) dan Kosongkan Airnya!
        if (beakerReceiverObject != null)
        {
            // Lepas dari genggaman VR terlebih dahulu jika sedang dipegang
            var receiverInteractable = beakerReceiverObject.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            if (receiverInteractable != null && receiverInteractable.isSelected)
            {
                receiverInteractable.enabled = false;
                receiverInteractable.enabled = true;
            }

            // [REVISI UTAMA]: Panggil ClearLiquid() duluan!
            // Ini akan memicu kode tambahan baru di BeakerReceiver untuk langsung men-Destroy partikel/efek reaksi aktif
            beakerReceiverObject.ClearLiquid();

            // Baru setelah efeknya bersih, pindahkan posisi koordinat fisiknya kembali ke tempat semula
            beakerReceiverObject.transform.position = receiverOrigPos;
            beakerReceiverObject.transform.rotation = receiverOrigRot;

            if (receiverRb != null)
            {
                receiverRb.linearVelocity = Vector3.zero;
                receiverRb.angularVelocity = Vector3.zero;
            }
        }

        Debug.Log("Seluruh Beaker laboratorium berhasil di-reset!");
    }
}