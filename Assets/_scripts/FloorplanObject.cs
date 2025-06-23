using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Floorplan", menuName ="ScriptableObjects/FloorplanObject")]
public class FloorplanObject : ScriptableObject
{
    public List<Room> rooms;
    public float wallHeight;
    public Material defaultFloorMaterial;
    public Material defaultWallMaterial;
    public ModelList modelList;
    [System.Serializable]
    public class FloorArea
    {
        public float x, y, w, h;
    }
    [System.Serializable]
    public class Door
    {
        public string name;
        public bool isHorizontal;
        public float x;       // se isHorizontal: posição X inicial; se vertical: X fixa
        public float y;
        public float z;// se isHorizontal: Y fixa; se vertical: Y inicial
        public float width;   // largura da porta no plano (eixo X se horizontal, eixo Z se vertical via y+width)
        public float height;  // altura da porta em Y
        public GameObject prefab; // prefab de porta a instanciar
    }
    [System.Serializable]
    public class Furniture
    {
        public string name;
        public float x, y, w, h, z,r,offset;
    }
    [System.Serializable]
    public class Room
    {
        public Material floorMaterial;
        public Material wallMaterial;
        public string name;
        public List<FloorArea> floor;
        public List<Furniture> furniture;
        public List<Door> doors;
    }

}
