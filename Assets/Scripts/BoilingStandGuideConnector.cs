using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class BoilingStandGuideConnector : MonoBehaviour
{
    [Header("Panduan Lab")]
    [SerializeField] private LabSafetyZone labSafetyZone;

    [Header("XR Socket Interactor")]
    [SerializeField] private XRSocketInteractor socketInteractor;

    private bool sudahMeletakkanBeaker = false;

    private void Awake()
    {
        if (socketInteractor == null)
        {
            socketInteractor = GetComponent<XRSocketInteractor>();
        }

        if (socketInteractor != null)
        {
            socketInteractor.selectEntered.AddListener(OnObjectMasukSocket);
        }
        else
        {
            Debug.LogWarning("[BoilingStandGuideConnector] XRSocketInteractor belum ditemukan di " + gameObject.name);
        }
    }

    private void OnDestroy()
    {
        if (socketInteractor != null)
        {
            socketInteractor.selectEntered.RemoveListener(OnObjectMasukSocket);
        }
    }

    private void OnObjectMasukSocket(SelectEnterEventArgs args)
    {
        if (sudahMeletakkanBeaker) return;

        GameObject objectMasuk = args.interactableObject.transform.gameObject;

        BeakerReceiver beakerReceiver = objectMasuk.GetComponentInParent<BeakerReceiver>();

        if (beakerReceiver != null)
        {
            sudahMeletakkanBeaker = true;

            if (labSafetyZone != null)
            {
                labSafetyZone.LetakkanBeakerBesarDiBoilingStand();
            }

            Debug.Log("[Guide] Beaker besar sudah diletakkan di boiling stand.");
        }
    }

    public void ResetGuide()
    {
        sudahMeletakkanBeaker = false;
    }
}