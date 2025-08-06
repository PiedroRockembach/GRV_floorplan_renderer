using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using System.IO;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _mainMenu;

    [SerializeField]
    private GameObject _gameMenu;

    [SerializeField]
    private Camera _camera;

    [SerializeField]
    private GameObject _cameraAxis;

    [SerializeField]
    private GameObject cameraPostionSlider;
    
    [SerializeField]
    private GameObject cameraZoomSlider;

    private float height, width;
    private void OnEnable()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "room_data_file.json");

        FloorplanManager.OnExecutionStart += disableMainMenu;
        FloorplanManager.OnUpdateRoomScale += setCameraPosition;
        FloorplanManager.OnExecutionEnd += enableMainMenu;

    }

    private void OnDisable()
    {
        FloorplanManager.OnExecutionStart -= disableMainMenu;
        FloorplanManager.OnUpdateRoomScale -= setCameraPosition;
        FloorplanManager.OnExecutionEnd -= enableMainMenu;
    }

    private void enableMainMenu() {
        _mainMenu.SetActive(true);
        _gameMenu.SetActive(false);

    }
    private void disableMainMenu() 
    {
        Debug.Log("disable menu");
        _mainMenu.SetActive( false);
        _gameMenu.SetActive( true);
    }

    private void setCameraPosition(float width, float height) {
        this.width = width;
        this.height = height;
        Debug.Log("width: " + width + " heigth: " + height);
        _cameraAxis.transform.position  = new Vector3(width / 2, 6, height / 2);
        _camera.transform.localPosition = new Vector3(0,0, -(Math.Max(width, height) / 1.5f));
    }

    public void RotateCamera() {
        Scrollbar slider = cameraPostionSlider.GetComponent<Scrollbar>();
        _cameraAxis.transform.eulerAngles = new Vector3(0, 360 * slider.value, 0);
        

    
    }
    public void ChangeZoom()
    {
        Scrollbar slider = cameraZoomSlider.GetComponent<Scrollbar>();
        float value = Math.Max(width, height);
        _camera.transform.localPosition = new Vector3(0, (Math.Max(width, height)) *  slider.value, -value / 1.5f + (-value * slider.value));
    }
}
