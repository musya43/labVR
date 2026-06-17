using UnityEngine;

public class LiquidArea : MonoBehaviour
{
    [SerializeField] private BeakerReceiver beakerReceiver;

    public BeakerReceiver Receiver => beakerReceiver;

    private void Reset()
    {
        beakerReceiver = GetComponentInParent<BeakerReceiver>();
    }
}