using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.Interaction.Toolkit;

public class FloorplanCanvas : MonoBehaviour
{
    [SerializeField] private FloorplanManager _manager;
    [SerializeField] private Transform topLeft;
    [SerializeField] private GameObject canvas;

    private GameObject _curentObject;
    private XRRayInteractor _interactor;
    public void OnHover(HoverEnterEventArgs args) {
        GameObject obj = _manager.SelectedCanvasObject;
        _interactor = args.interactorObject.transform.gameObject.GetComponent<XRRayInteractor>();
        if (obj != null)
        {
            _curentObject = Instantiate(obj);
            _curentObject.GetComponent<Rescale3DObject>().FitBoxSize(0.4f);
            _curentObject.transform.rotation = Quaternion.identity;
            _curentObject.transform.Rotate(90, 180, 0);
            _curentObject.transform.parent = canvas.transform;
           
            _curentObject.transform.position = Vector3.zero;

        }
    
    }

    private void Update()
    {
        if (_curentObject == null) return;
        if (_interactor && _interactor.TryGetCurrent3DRaycastHit(out RaycastHit rightHit))
        {
            MoveObject((rightHit.point));
        }
    }
    private void MoveObject(Vector3 pos) {
        Vector3 newpos = new Vector3();
        float leftLimit = topLeft.position.x + _curentObject.transform.localScale.x;
        Debug.Log("LeftLimit: " + leftLimit);
        Vector3 canvasPos = canvas.transform.position;
        newpos.x = pos.x  < leftLimit ? leftLimit  : pos.x;
        //newpos.x = pos.x + (_curentObject.transform.localScale.x /2 ) > topLeft.position.x + canvas.transform.localScale.x? topLeft.position.x + transform.localScale.x: pos.x;

        _curentObject.transform.position = new Vector3(newpos.x, pos.y, canvasPos.z);
    }
    public void OnLeaveHover() {
        Destroy(_curentObject);
        _interactor = null;
    }
    public void OnSelect()
    {
        Debug.Log("selecionou");
        _curentObject = null;
    }
}
