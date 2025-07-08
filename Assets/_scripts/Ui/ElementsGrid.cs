using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ElementsGrid : MonoBehaviour
{
    [SerializeField] private Transform TopLeft;
    [SerializeField] private GameObject tablet;
    [SerializeField] private float margin;
    [SerializeField] private ModelList modelList;
    [SerializeField] private GameObject tile;
    void Start()
    {
        CreateGrid();
    }
    public void CreateGrid()
    {
        List<GameObjectEntry> entries = modelList.GetEntries();
        Vector3 tabletSize = tablet.transform.localScale;
        float length = entries.Count;
        int cols = (int)Mathf.Ceil(Mathf.Sqrt(length));
        int rows = (int)Mathf.Ceil(length / cols);

        float tileSize = Mathf.Min((tabletSize.x - margin) / cols, (tabletSize.y - margin) / rows);
        float gapX = (tabletSize.x - margin - (rows * tileSize)) / (rows + 1);
        float gapY = (tabletSize.y - margin - (cols * tileSize))/ (cols + 1);
        Debug.Log("tabletSize");
        Debug.Log(tabletSize); 
        Debug.Log("Rows");
        Debug.Log(rows);
        Debug.Log("tileSize");
        Debug.Log(tileSize);
        Debug.Log("times");
        Debug.Log(rows*tileSize);
        float left = TopLeft.transform.position.x + (margin / 2) + gapX;
        float top = TopLeft.transform.position.y - (margin / 2) - gapY;
        float z = TopLeft.transform.position.z - 0.15f;
        int cont = 0;

        Debug.Log("gapX");
        Debug.Log(tabletSize.x - (rows * tileSize));
        for (int c = 0; c < cols; c++)
        {
            for (int r = 0; r < rows; r++)
            {
                Debug.Log("left");
                Debug.Log(left);


                if (cont == length) { return; }
                Vector3 objectPosition = new(left + (tileSize / 2), top - (tileSize / 2), z);
                GameObject newTile = Instantiate(tile); 
                newTile.transform.position = objectPosition;
                newTile.transform.localScale = new Vector3(tileSize, tileSize, tileSize);
                newTile.transform.parent = tablet.transform;
                newTile.name = entries[cont].value.name + "_tile";
                ElementMenuTile menuConfig = newTile.GetComponent<ElementMenuTile>();
                menuConfig.StartPosition = newTile.transform.position;
                menuConfig.startScale = newTile.transform.localScale;
                XRGrabInteractable xr = newTile.GetComponent<XRGrabInteractable>();
                xr.colliders.Add(newTile.GetComponent<Collider>());

                GameObject prefab = Instantiate(entries[cont].value, objectPosition, Quaternion.identity);
                Rescale3DObject rs = prefab.GetComponent<Rescale3DObject>();
                if (rs != null) {
                    rs.FitBoxSize(tileSize);
                }
                prefab.transform.position = newTile.transform.position + new Vector3(0, 0, 0.15f);
                prefab.transform.rotation = new Quaternion(0f, 180f,0f, 0f);
                prefab.name = entries[cont].value.name + "_menu_item";
                prefab.transform.parent = newTile.transform;

                
                cont++;
                left += tileSize + gapX;
            }

            
            top -= tileSize + gapY;
            left = TopLeft.transform.position.x + gapX + (margin/2);

        }
    }
}
