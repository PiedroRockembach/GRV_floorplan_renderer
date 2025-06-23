using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Rescale3DObject : MonoBehaviour
{
    public GameObject go;

    Vector3 getBoundSize()
    {
        Bounds bounds = new Bounds(go.transform.position, Vector3.zero);
        Renderer[] meshRenderes = go.GetComponentsInChildren<Renderer>(true)
            .Where(mf => mf.gameObject != go.gameObject).ToArray();

        if(meshRenderes.Length > 0)
        {
            foreach( var ms in meshRenderes)
            {
                bounds.Encapsulate(ms.bounds);
            }
        } 
        return bounds.size;
    }
    public void FitSize(Vector3 targetSize) {
        
        if (go == null) {
            return;
        }
        Vector3 currentSize = getBoundSize();
        Debug.Log(gameObject.name);
        Debug.Log("bounds");
        Debug.Log(currentSize);
        Vector3 scale = new Vector3();
        scale.x =  targetSize.x / currentSize.x;
        scale.y =   targetSize.y / currentSize.y;
        scale.z =   targetSize.z / currentSize.z;
        go.transform.localScale = new Vector3(1,1,1);

        Vector3 newScale = new Vector3(
            go.transform.localScale.x * scale.x,
            go.transform.localScale.y * scale.y,
            go.transform.localScale.z * scale.z
        );


        go.transform.localScale = newScale;

        Debug.Log(gameObject.name);
        Debug.Log("new scale");
        Debug.Log(newScale);
    }
}
