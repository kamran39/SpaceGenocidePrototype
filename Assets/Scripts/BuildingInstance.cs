// ======= BuildingInstance.cs =======
using UnityEngine;


public class BuildingInstance : MonoBehaviour
{
    public BuildingData data;
    public Vector2Int tileOrigin;


    public void Initialize(BuildingData data, Vector2Int origin)
    {
        this.data = data;
        this.tileOrigin = origin;
// attach panel, interactions etc. For prototype, keep simple.
    }
}