using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class LiquidGrabGuideConnector : MonoBehaviour
{
    [Header("Panduan Lab")]
    [SerializeField] private LabSafetyZone labSafetyZone;

    [Header("XR Grab Interactable Cairan")]
    [SerializeField] private XRGrabInteractable grabInteractable;

    private static int jumlahCairanDiambil = 0;
    private bool cairanIniSudahDiambil = false;

    private void Awake()
    {
        if (grabInteractable == null)
        {
            grabInteractable = GetComponent<XRGrabInteractable>();
        }

        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnCairanDiambil);
        }
        else
        {
            Debug.LogWarning("[LiquidGrabGuideConnector] XRGrabInteractable belum ditemukan di " + gameObject.name);
        }
    }

    private void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnCairanDiambil);
        }
    }

    private void OnCairanDiambil(SelectEnterEventArgs args)
    {
        if (cairanIniSudahDiambil) return;

        cairanIniSudahDiambil = true;
        jumlahCairanDiambil++;

        Debug.Log("[Guide] Cairan diambil. Jumlah cairan: " + jumlahCairanDiambil);

        if (jumlahCairanDiambil >= 2)
        {
            if (labSafetyZone != null)
            {
                labSafetyZone.AmbilDuaCairanDiRak();
            }

            Debug.Log("[Guide] Dua cairan sudah diambil.");
        }
    }

    public static void ResetJumlahCairanDiambil()
    {
        jumlahCairanDiambil = 0;
    }

    public void ResetGuide()
    {
        cairanIniSudahDiambil = false;
    }
}