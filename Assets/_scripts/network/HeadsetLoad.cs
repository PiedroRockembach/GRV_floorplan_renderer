using Photon.Pun;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HeadsetLoad : MonoBehaviourPunCallbacks
{
    private void Start()
    {
        Debug.Log("conectando...");
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("conectado");
        SceneManager.LoadScene("Headset");
    }
}
