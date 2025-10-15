// ======= TileGrid.cs (Simple tile occupancy) =======
using System.Collections.Generic;
using UnityEngine;


// Attach to a root GameObject that represents the grid (2D top-down prototype)
public class TileGrid : MonoBehaviour
{
    public int width = 50;
    public int height = 50;
    public float tileSize = 1f;


    private HashSet<Vector2Int> occupied = new HashSet<Vector2Int>();


    public bool IsAreaFree(Vector2Int origin, int w, int h)
    {
        for (int x = 0; x < w; x++)
        for (int y = 0; y < h; y++)
            if (occupied.Contains(origin + new Vector2Int(x, y)))
                return false;
        return true;
    }


    public void OccupyArea(Vector2Int origin, int w, int h)
    {
        for (int x = 0; x < w; x++)
        for (int y = 0; y < h; y++)
            occupied.Add(origin + new Vector2Int(x, y));
    }


    public void FreeArea(Vector2Int origin, int w, int h)
    {
        for (int x = 0; x < w; x++)
        for (int y = 0; y < h; y++)
            occupied.Remove(origin + new Vector2Int(x, y));
    }


    public Vector3 TileToWorld(Vector2Int tile)
    {
        return transform.position + new Vector3((tile.x + 0.5f) * tileSize, (tile.y + 0.5f) * tileSize, 0);
    }


    public Vector2Int WorldToTile(Vector3 worldPosition)
    {
        Vector3 local = worldPosition - transform.position;
        int x = Mathf.FloorToInt(local.x / tileSize);
        int y = Mathf.FloorToInt(local.y / tileSize);
        return new Vector2Int(x, y);
    }
}