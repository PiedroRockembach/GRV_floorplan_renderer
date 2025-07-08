using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElementMenuTile : MonoBehaviour
{
    public Vector3 StartPosition;
    public Vector3 startScale;

    public void GoBackToStartPosition() { 
        transform.position = StartPosition;
    }

}
