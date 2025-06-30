using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnLampOn : MonoBehaviour
{
    
    public GameObject Light;
    private bool isActive = true;
    public void SwitchLamp() {
        isActive = !isActive;
        Light.SetActive(isActive);
        Debug.Log("swtch");
    }
}
