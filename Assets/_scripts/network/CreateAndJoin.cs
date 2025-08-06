using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
public class CreateAndJoin : MonoBehaviourPunCallbacks
{

    public static void JoinRoom(string roomName) {
        PhotonNetwork.JoinRoom(roomName);
    }

    public override void OnCreatedRoom()
    {
        Debug.Log("joined the lobby");
        FloorplanManager.OnExecutionStart?.Invoke();
    }
    public override void OnJoinedRoom()
    {
        Debug.Log("joined the room");

    }
}
