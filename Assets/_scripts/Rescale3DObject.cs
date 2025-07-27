using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static FloorplanObject;

public class Rescale3DObject : MonoBehaviour
{
    public GameObject go;

    public Vector3 GetBoundSize()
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
    public void FitBoxSize(float targetSize) {
        if (go == null)
        {
            return;
        }
        transform.localScale = new Vector3(targetSize, targetSize, targetSize);
        Vector3 currentSize = GetBoundSize();
        float[] values = { currentSize.x, currentSize.y, currentSize.z };
        float lagestSide = Mathf.Max(values);
        float newSize = targetSize * targetSize / lagestSide;
        transform.localScale = new Vector3(newSize, newSize, newSize);
        

    }

    public void FitSize(Vector3 targetSize, float r) {
        
        if (go == null) {
            return;
        }
        Vector3 currentSize = GetBoundSize();
        Vector3 scale = new Vector3();
        scale.x =  targetSize.x / currentSize.x;
        scale.y =   targetSize.y / currentSize.y;
        scale.z =   targetSize.z / currentSize.z;
        transform.localScale = new Vector3(1,1,1);

        Vector3 newScale = new Vector3(
            go.transform.localScale.x * scale.x,
            go.transform.localScale.y * scale.y,
            go.transform.localScale.z * scale.z
        );


        transform.localScale = newScale;
        transform.localRotation = Quaternion.Euler(0f, r, 0f);

    }
}
