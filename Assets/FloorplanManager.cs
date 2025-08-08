using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static FloorplanObject;
using System.Text.Json;
using Photon.Pun;

public class FloorplanManager : Singleton
{
    public static Action OnExecutionStart;
    public static Action OnExecutionEnd;
    public static Action OnExecutionReload;
    public static Action<float, float> OnUpdateRoomScale;

    private GameObject room;
    
    public void CreateFloorplan()
    {
        string execPath = Path.Combine(Application.streamingAssetsPath, "interface.py");
        var startInfo = new System.Diagnostics.ProcessStartInfo();
        startInfo.FileName = "python";
        startInfo.Arguments = execPath +" " + Path.Combine(Application.persistentDataPath, "floorplanRenderer");
        startInfo.UseShellExecute = true;
        System.Diagnostics.Process.Start(startInfo);
     
    }
    public void UsePreviousFloorplan() {
        FloorplanManager.OnExecutionStart?.Invoke();
    }

    public void GoBackToMainMenu() {
        FloorplanManager.OnExecutionEnd?.Invoke();
    }
    public void Reload()
    {
        OnExecutionReload?.Invoke();
    }
}
