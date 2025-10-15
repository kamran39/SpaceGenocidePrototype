// ======= BuildingData.cs (ScriptableObject) =======
using UnityEngine;


public enum BuildingCategory { Production, Utility, Housing, Pipe }


[CreateAssetMenu(menuName = "Colony/BuildingData")]
public class BuildingData : ScriptableObject
{
    public string buildingName;
    public BuildingCategory category;
    public Sprite icon;
    [TextArea] public string briefDescription;


    [System.Serializable]
    public struct ResourceCost { public string resourceId; public int amount; }
    public ResourceCost[] costs;


    public float buildTimeHours = 1f; // simplified time


// footprint in tiles (width x height) -- anchor at bottom-left
    public int width = 1;
    public int height = 1;


// placement rules (simplified flags for prototype)
    public bool requiresPipeConnection = false;
    public bool requiresSpecificTileTag = false;
    public string requiredTileTag;


    public bool allowUpgradeOnExisting = false;
    public BuildingData upgradeTarget;
}