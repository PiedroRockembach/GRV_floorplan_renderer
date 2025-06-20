using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Rescale3DObject : MonoBehaviour
{
    public GameObject model;
    public GameObject go;
   // public MeshRenderer meshRenderer;
    [SerializeField]
    private bool combine;
    void Start()
    {
        if (combine)
            CombineMeshes();

    }


    void CombineMeshes()
    {
        MeshFilter[] meshFilters = go.GetComponentsInChildren<MeshFilter>(true)
            .Where(mf => mf.gameObject != go.gameObject).ToArray();
        List<Material> materials = new List<Material>();
        List<List<CombineInstance>> combineInstancesPerMaterial = new List<List<CombineInstance>>();

        // Vamos organizar os CombineInstances por material
        foreach (MeshFilter mf in meshFilters)
        {
            MeshRenderer mr = mf.GetComponent<MeshRenderer>();
            if (mr == null) continue;

            for (int i = 0; i < mr.sharedMaterials.Length; i++)
            {
                Material mat = mr.sharedMaterials[i];
                int matIndex = materials.IndexOf(mat);
                if (matIndex == -1)
                {
                    materials.Add(mat);
                    combineInstancesPerMaterial.Add(new List<CombineInstance>());
                    matIndex = materials.Count - 1;
                }

                CombineInstance ci = new CombineInstance();
                ci.mesh = mf.sharedMesh;
                ci.subMeshIndex = i;
                ci.transform = transform.worldToLocalMatrix * mf.transform.localToWorldMatrix;



                combineInstancesPerMaterial[matIndex].Add(ci);
            }

            mf.gameObject.SetActive(false); // desativa o objeto filho
        }

        // Agora combinamos os meshes por material
        Mesh combinedMesh = new Mesh();
        List<Mesh> meshesPerMaterial = new List<Mesh>();

        for (int i = 0; i < combineInstancesPerMaterial.Count; i++)
        {
            Mesh mesh = new Mesh();
            mesh.CombineMeshes(combineInstancesPerMaterial[i].ToArray(), true, true);
            meshesPerMaterial.Add(mesh);
        }

        // Vamos juntar os meshes por material em uma só mesh com submeshes
        CombineInstance[] finalCombine = new CombineInstance[meshesPerMaterial.Count];
        for (int i = 0; i < meshesPerMaterial.Count; i++)
        {
            finalCombine[i] = new CombineInstance();
            finalCombine[i].mesh = meshesPerMaterial[i];
            finalCombine[i].subMeshIndex = 0;
            finalCombine[i].transform = Matrix4x4.identity;
        }

        combinedMesh.CombineMeshes(finalCombine, false, false); // false para manter os submeshes

        // Adiciona MeshFilter e MeshRenderer ao objeto atual
        MeshFilter mfFinal = go.AddComponent<MeshFilter>();
        mfFinal.mesh = combinedMesh;

        MeshRenderer mrFinal = go.AddComponent<MeshRenderer>();
        mrFinal.materials = materials.ToArray();
        go.SetActive(true);
        go.transform.position = transform.position;
        go.transform.rotation = transform.rotation;
        go.transform.localScale = transform.localScale;
        this.model = go;

    }
    public void FitSize(Vector3 targetSize) {
        
        Debug.Log("antes");
        MeshFilter meshFilter = null;
        if (model != null) {
            meshFilter = model.GetComponent<MeshFilter>();
        }
            
        if (meshFilter == null) return;
       // Debug.Log("entrou");
       // Bounds bounds = meshRenderer.bounds;
       // Vector3 currentSize = bounds.size;
       // Vector3 scale = model.transform.localScale;
       // if (currentSize.x < 0.1f) currentSize.x = 1;
       // if (currentSize.y < 0.1f) currentSize.y = 1;
        //if (currentSize.z < 0.1f) currentSize.z = 1;
      
        //if (currentSize.x > 0) scale.x *= targetSize.x / currentSize.x;
        //if (currentSize.y > 0) scale.y *= targetSize.y / currentSize.y;
        //if (currentSize.y > 0) scale.z *= targetSize.z / currentSize.z;


        
        Vector3 originalSize = meshFilter.sharedMesh.bounds.size; // tamanho original do mesh sem escala
        Debug.Log("original size");
        Debug.Log(originalSize);

        // Escala final = tamanho desejado / tamanho do mesh original
        Vector3 newScale = new Vector3(
            targetSize.x / originalSize.x,
            targetSize.y / originalSize.y,
            targetSize.z / originalSize.z
        );
        go.transform.localScale = newScale;
        Debug.Log(gameObject.name);
        Debug.Log("new scale");
        Debug.Log(newScale);
    }
}
