using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class VRDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public Transform doorPivot;
    public float openAngle = 90f;
    public float closeAngle = 0f;
    public float speed = 3f;

    [Header("Door State")]
    public bool isOpen = false;

    private Quaternion closedRotation;
    private Quaternion openedRotation;

    private void Start()
    {
        if (doorPivot == null)
        {
            doorPivot = transform;
        }

        closedRotation = doorPivot.localRotation;
        openedRotation = Quaternion.Euler(
            doorPivot.localEulerAngles.x,
            doorPivot.localEulerAngles.y + openAngle,
            doorPivot.localEulerAngles.z
        );
    }

    private void Update()
    {
        Quaternion targetRotation = isOpen ? openedRotation : closedRotation;

        doorPivot.localRotation = Quaternion.Lerp(
            doorPivot.localRotation,
            targetRotation,
            Time.deltaTime * speed
        );
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;
    }

    public void OpenDoor()
    {
        isOpen = true;
    }

    public void CloseDoor()
    {
        isOpen = false;
    }
}