using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using System.Linq;

public class ElementMenuTile : MonoBehaviour
{
    [SerializeField] private FloorplanManager _manager;

    public Vector3 StartPosition;
    public Vector3 StartScale;
    public Quaternion StartRotation;

    public GameObject ChildElement;
    private void OnEnable()
    {
        FloorplanManager.ChangeSelectedCanvasObject += SelectHandler;
    }
    private void OnDisable()
    {
        FloorplanManager.ChangeSelectedCanvasObject -= SelectHandler;
    }
    private void Start()
    {
        _manager = FindObjectOfType<FloorplanManager>();
    }
    public void GoBackToStartPosition() { 
        transform.position = StartPosition;
    }

    public void OnSelect()
    {
        FloorplanManager.ChangeSelectedCanvasObject?.Invoke(ChildElement);
    }
    private void SelectHandler(GameObject go) {
        if (go == ChildElement)
        {
            Select();
        }
        else {
            Discelect();
        }
    }
    public void Select() {
        
        foreach (Renderer child in gameObject.GetComponentsInChildren<Renderer>(true)) {
            Outline otl = child.gameObject.AddComponent<Outline>();
            otl.OutlineColor = Color.yellow;
            otl.OutlineWidth = 4;

        }
        _manager.SelectedCanvasObject = ChildElement;
    }
    public void Discelect() { 
        transform.position = StartPosition;
        transform.transform.localScale = StartScale;
        transform.rotation = StartRotation;
        foreach (Renderer child in gameObject.GetComponentsInChildren<Renderer>(true))
        {
          Destroy(child.gameObject.GetComponent<Outline>());
        }
    }

}
