using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorplanManager : Singleton
{
    public static Action<GameObject> ChangeSelectedCanvasObject;
    
    public GameObject SelectedCanvasObject;

    private List<FloorplanObject.Furniture> furnitures = new();
    private string roomName = "Room";
    private float roomHeight;
    private float roomWidth;
    public void SetRoomHeight(float h) {  if(h > 0) roomHeight  = h;} 
    public void SetRoomWidth(float w) {  if(w > 0)roomWidth = w;}

   public void AddFurnature(FloorplanObject.Furniture f)
    {
        furnitures.Add(f);
    }

    public bool UpdateFurniture(FloorplanObject.Furniture prev, FloorplanObject.Furniture f)
    {
        foreach (FloorplanObject.Furniture furn in furnitures)
        {
            if(furn.Equals(prev))
            {
                furnitures[furnitures.IndexOf(furn)] = f;
                return true;
            }
        }
        return false;
    }

    public void GetFloorplan()
    {
        FloorplanObject.Room room = new FloorplanObject.Room();
        room.name = roomName;
        room.furniture = furnitures;

    }
}
