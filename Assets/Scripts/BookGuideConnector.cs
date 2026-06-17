using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BookGuideConnector : MonoBehaviour
{
    [Header("Panduan Lab")]
    [SerializeField] private LabSafetyZone labSafetyZone;

    [Header("XR Interactable Buku")]
    [SerializeField] private XRBaseInteractable bookInteractable;

    private bool sudahBukaBuku = false;

    private void Awake()
    {
        if (bookInteractable == null)
        {
            bookInteractable = GetComponent<XRBaseInteractable>();
        }

        if (bookInteractable != null)
        {
            bookInteractable.selectEntered.AddListener(OnBookInteracted);
        }
        else
        {
            Debug.LogWarning("[BookGuideConnector] XRBaseInteractable belum ditemukan di " + gameObject.name);
        }
    }

    private void OnDestroy()
    {
        if (bookInteractable != null)
        {
            bookInteractable.selectEntered.RemoveListener(OnBookInteracted);
        }
    }

    private void OnBookInteracted(SelectEnterEventArgs args)
    {
        if (sudahBukaBuku) return;

        sudahBukaBuku = true;

        if (labSafetyZone != null)
        {
            labSafetyZone.BukaBukuResep();
        }

        Debug.Log("[Guide] Buku resep sudah dibuka/diambil.");
    }

    public void ResetGuide()
    {
        sudahBukaBuku = false;
    }
}