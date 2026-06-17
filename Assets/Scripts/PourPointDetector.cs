using UnityEngine;

public class PourPointDetector : MonoBehaviour
{
    [SerializeField] private BeakerWaterPourer pourer;

    private void Reset()
    {
        pourer = GetComponentInParent<BeakerWaterPourer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        LiquidArea liquidArea = other.GetComponent<LiquidArea>();

        if (liquidArea != null)
        {
            pourer.SetTarget(liquidArea.Receiver);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        LiquidArea liquidArea = other.GetComponent<LiquidArea>();

        if (liquidArea != null)
        {
            pourer.ClearTarget(liquidArea.Receiver);
        }
    }
}