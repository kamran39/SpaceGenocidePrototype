// ======= ConstructionManager.cs (Handles UI -> placement -> orders) =======
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;


public class ConstructionManager : MonoBehaviour
{
    public static ConstructionManager Instance { get; private set; }


    public TileGrid tileGrid;
    public Camera worldCamera;


    [Header("Preview")]
    public GameObject previewPrefab; // simple sprite object used for silhouette
    private GameObject currentPreview;
    private BuildingData selectedBuilding;
    private bool isPlacing = false;


    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this.gameObject);
        Instance = this;
    }
    
    private void Update()
    {
        if (!isPlacing) return;


// follow mouse
        Vector3 mouseWorld = worldCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2Int tile = tileGrid.WorldToTile(mouseWorld);


// snap to tile origin
        Vector3 previewPos = tileGrid.TileToWorld(tile);
        previewPos.z = -0.1f;
        currentPreview.transform.position = previewPos;


        bool canPlace = tileGrid.IsAreaFree(tile, selectedBuilding.width, selectedBuilding.height);
        UpdatePreviewColor(canPlace);


        if (Input.GetMouseButtonDown(0))
        {
            if (canPlace)
            {
                CreateOrder(tile);
                EndPlacing();
            }
            else
            {
// feedback: invalid placement
                Debug.Log("Invalid placement");
            }
        }


        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
        {
            CancelPlacement();
        }
    }


    private void UpdatePreviewColor(bool valid)
    {
        var sr = currentPreview.GetComponent<SpriteRenderer>();
        if (sr == null) return;
        sr.color = valid ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.5f);
    }


    public void StartPlacing(BuildingData data)
    {
        if (isPlacing) EndPlacing();
        selectedBuilding = data;
        isPlacing = true;
        currentPreview = Instantiate(previewPrefab,Vector3.zero, Quaternion.identity,transform);
        var sr = currentPreview.GetComponent<Image>();
        if (sr) sr.sprite = data.icon;
    }
    
    public void EndPlacing()
    {
        isPlacing = false;
        selectedBuilding = null;
        if (currentPreview) Destroy(currentPreview);
    }


    public void CancelPlacement()
    {
        Debug.Log("Placement cancelled");
        EndPlacing();
    }


    private void CreateOrder(Vector2Int tileOrigin)
    {
// In prototype: immediately deduct resources is omitted (assume enough).
        var order = new ConstructionOrder(ConstructionType.Building)
        {
            buildingData = selectedBuilding,
            tileOrigin = tileOrigin,
            remainingHours = selectedBuilding.buildTimeHours,
            isUpgrade = false
        };


// instantiate a placeholder under-construction object
        var go = new GameObject("UnderConstruction_" + selectedBuilding.buildingName);
        go.transform.position = tileGrid.TileToWorld(tileOrigin);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = selectedBuilding.icon;
        sr.sortingOrder = 10;
        var under = go.AddComponent<UnderConstructionBehaviour>();
        under.Initialize(order);
        order.placeholderInstance = go;


        tileGrid.OccupyArea(tileOrigin, selectedBuilding.width, selectedBuilding.height);


        ConstructionQueue.Instance.Enqueue(order);


        Debug.Log($"Enqueued construction of {selectedBuilding.buildingName} at {tileOrigin}");
    }
}