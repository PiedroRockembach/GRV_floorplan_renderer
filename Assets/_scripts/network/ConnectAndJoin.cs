using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Realtime;
using System;
using TMPro;

public class ConnectAndJoin : MonoBehaviourPunCallbacks
{
    // Start is called before the first frame update
    [SerializeField]
    public TMP_InputField roomName;

    [SerializeField]
    public GameObject _menu;

    [SerializeField]
    public GameObject _camera;
    public void connectToMaster()
    {
        Debug.Log("conectando...");
        try { 
            PhotonNetwork.JoinLobby();
        } catch (Exception e)
        {
            Debug.Log(e);
        }
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("juntou ao lobby");
        try {
            PhotonNetwork.JoinRoom(roomName.text);
        } catch( Exception e) {
            Debug.LogError(e);
        }
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("joined the room");
        _menu.SetActive(false);
        setCameraPosition();
        FloorplanManager.OnExecutionStart?.Invoke();

    }

    private void setCameraPosition()
    {
        FloorplanBuilder fb = FindAnyObjectByType<FloorplanBuilder>();
        float width = fb.transform.localScale.x;
        float height = fb.transform.localScale.y;
        Debug.Log("WIDTH: " +  width);
        Debug.Log("HEIGTH: " + height);
        _camera.transform.position = new Vector3(width / 2, 0, height / 2);

    }
}
