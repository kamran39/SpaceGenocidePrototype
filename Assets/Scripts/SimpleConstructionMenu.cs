// ======= SimpleConstructionMenu.cs (UI stub) =======
using UnityEngine;
using UnityEngine.UI;


// Drop this on a UI Canvas. Wire a vertical layout and a button prefab.
public class SimpleConstructionMenu : MonoBehaviour
{
    public BuildingData[] buildings;
    public Transform buttonParent;
    public Button buttonPrefab;


    private void Start()
    {
        foreach (var b in buildings)
        {
            var btn = Instantiate(buttonPrefab, buttonParent);
            btn.GetComponentInChildren<Text>().text = b.buildingName;
            btn.onClick.AddListener(() => OnBuildingSelected(b));
        }
    }


    private void OnBuildingSelected(BuildingData data)
    {
        ConstructionManager.Instance.StartPlacing(data);
// close panel in real UI -- omitted in prototype
    }
}