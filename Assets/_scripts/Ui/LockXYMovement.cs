using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class LockXYMovement : MonoBehaviour
{
    private XRGrabInteractable grab;
    private float fixedZ;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        fixedZ = transform.position.z;

        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        // Enquanto estiver sendo segurado, trava o Z
        grab.trackPosition = false; // para controlar manualmente
        grab.trackRotation = true;
    }

    void OnRelease(SelectExitEventArgs args)
    {
        grab.trackPosition = true; // volta ao normal
    }

    void Update()
    {
        // Só trava enquanto está sendo segurado
        if (grab.isSelected)
        {
            Vector3 pos = transform.position;
            pos.z = fixedZ;
            transform.position = pos;
        }
    }
}

