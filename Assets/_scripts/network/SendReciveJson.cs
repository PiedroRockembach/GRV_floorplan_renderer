using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SendReciveJson : MonoBehaviour
{
    private bool isHost = false;
    private void OnEnable()
    {
        FloorplanManager.OnExecutionReload += SendJson;
    }
    public void SendJson() {
        Debug.Log("enviando json");
        string path = Path.Combine(Application.streamingAssetsPath, "room_data_file.json");

        if (!File.Exists(path))
        {
            Debug.LogError("JSON não encontrado em StreamingAssets!");
            return;
        }
        string json = File.ReadAllText(path);
        isHost = true;
        GetComponent<PhotonView>().RPC("GetJson", RpcTarget.All, json);

    }

    [PunRPC]
    public void GetJson(string json)
    {
        if (isHost){ return; }
        File.WriteAllText(Path.Combine(Application.persistentDataPath, "room_data_file.json"), json);
        Debug.Log(json);
        FloorplanManager.OnExecutionReload?.Invoke(); 
    }
}
