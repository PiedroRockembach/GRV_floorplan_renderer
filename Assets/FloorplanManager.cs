using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class FloorplanManager : Singleton
{
    public static Action OnExecutionStart;
    public static Action OnExecutionEnd;
    public static Action OnExecutionReload;
    public static Action<float, float> OnUpdateRoomScale;

    private GameObject room;
    
    public void CreateFloorplan()
    {
        string execPath = Path.Combine(Application.dataPath, "_scripts", "UI", "interface.py");
        var startInfo = new System.Diagnostics.ProcessStartInfo();
        startInfo.FileName = "python";
        startInfo.Arguments = execPath;
        startInfo.UseShellExecute = false;
        System.Diagnostics.Process.Start(startInfo);
       
        
        FloorplanManager.OnExecutionStart?.Invoke();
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
