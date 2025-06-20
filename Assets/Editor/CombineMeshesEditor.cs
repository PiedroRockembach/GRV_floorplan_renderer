using UnityEngine;
using UnityEditor;

public class MeshCombinerMenu
{
    [MenuItem("Ferramentas/Combinar Meshes Selecionado")]
    static void CombineSelectedMeshes()
    {
        if (Selection.activeGameObject == null)
        {
            Debug.LogWarning("Selecione um GameObject com filhos a serem combinados.");
            return;
        }
        var go = Selection.activeGameObject;

        MeshFilter[] meshFilters = go.GetComponentsInChildren<MeshFilter>();
        CombineInstance[] combine = new CombineInstance[meshFilters.Length];

        for (int i = 0; i < meshFilters.Length; i++)
        {
            combine[i].mesh = meshFilters[i].sharedMesh;
            combine[i].transform = meshFilters[i].transform.localToWorldMatrix;
            meshFilters[i].gameObject.SetActive(false);
        }

        Mesh combinedMesh = new Mesh();
        combinedMesh.CombineMeshes(combine);

        var mf = go.GetComponent<MeshFilter>();
        if (mf == null) mf = go.AddComponent<MeshFilter>();
        mf.mesh = combinedMesh;

        var mr = go.GetComponent<MeshRenderer>();
        if (mr == null) mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterials = meshFilters[0].GetComponent<MeshRenderer>().sharedMaterials;

        go.SetActive(true);

        Debug.Log("Meshes combinados em: " + go.name);
    }
}
