using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChangeText : MonoBehaviour
{
    public TextMeshProUGUI text;
    public TMP_InputField input;

    public void ChangeField() { 
        text.text = input.text;
        input.text = null;
    }
}
