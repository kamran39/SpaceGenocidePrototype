// ======= ConstructionOrder.cs =======
using UnityEngine;


public enum ConstructionType { Building, Pipe, Dismantle }


public class ConstructionOrder
{
    public ConstructionType type;
    public BuildingData buildingData; // for building orders
    public Vector2Int tileOrigin; // for tile based placement
    public float remainingHours;
    public bool isUpgrade;
    public GameObject placeholderInstance; // visual under-construction object


    public ConstructionOrder(ConstructionType type)
    {
        this.type = type;
    }
}