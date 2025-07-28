using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using System.IO;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _mainMenu;

    [SerializeField]
    private Camera _camera;

    [SerializeField]
    private GameObject _cameraAxis;

    [SerializeField]
    private GameObject _usePreviousRoomBtn;

    private void OnEnable()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "room_data_file.json");

        if (!File.Exists(path))
        {
            _usePreviousRoomBtn.SetActive(false);
        } else
        {
            _usePreviousRoomBtn.SetActive(true);
        }

            FloorplanManager.OnRoomBilt += disableMainMenu;
        FloorplanManager.OnUpdateRoomScale += setCameraPosition;

    }

    private void OnDisable()
    {
        FloorplanManager.OnRoomBilt -= disableMainMenu;
        FloorplanManager.OnUpdateRoomScale -= setCameraPosition;
    }

    private void disableMainMenu() 
    {
        _mainMenu.SetActive( false);
    }

    private void setCameraPosition(float width, float height) {
        _cameraAxis.transform.position = new Vector3(width / 2, 4, height / 2);
    }
}
