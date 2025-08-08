using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
public class ConnecToServer : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private TMP_InputField roomName;

    public void connectToMaster()
    {
       /* if (roomName == null | roomName.text == "")
        {
            return;
        }*/
        PhotonNetwork.ConnectUsingSettings();
    }
    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("connected to server");
        CreateRoom(roomName.text);
    }

    public void CreateRoom(string roomName)
    {
        PhotonNetwork.CreateRoom(roomName, new RoomOptions() { MaxPlayers = 2 }, TypedLobby.Default, null);
    }

    public override void OnCreatedRoom()
    {
        Debug.Log("Room created successfully");
        FloorplanManager.OnExecutionStart?.Invoke();
    }
    public void JoinRoom(string roomName)
    {
        PhotonNetwork.JoinRoom(roomName);
    }
    public void JoinRoom()
    {
        PhotonNetwork.JoinRoom(roomName.text);
    }
    public override void OnJoinedRoom()
    {
        Debug.Log("joined the room");

    }
}
