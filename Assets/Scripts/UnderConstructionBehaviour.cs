// ======= UnderConstructionBehaviour.cs =======
using UnityEngine;


public class UnderConstructionBehaviour : MonoBehaviour
{
    private ConstructionOrder order;
    private float hoursWorked = 0f;


    public void Initialize(ConstructionOrder order)
    {
        this.order = order;
    }


    private void Update()
    {
// For prototype: advance construction automatically by game-time seconds -> hours mapping
// We'll map 1 real second = 0.1 game hours (adjustable)
        float deltaHours = Time.deltaTime * 0.1f;
        if (order.remainingHours > 0)
        {
            order.remainingHours -= deltaHours;
// visual progress (scale) - simple
            float progress = 1f - Mathf.Clamp01(order.remainingHours / order.buildingData.buildTimeHours);
            transform.localScale = Vector3.one * (0.6f + progress * 0.4f);


            if (order.remainingHours <= 0)
            {
                FinishConstruction();
            }
        }
    }


    private void FinishConstruction()
    {
        Debug.Log("Construction finished: " + order.buildingData.buildingName);
// swap placeholder with functional building
        var built = new GameObject("Building_" + order.buildingData.buildingName);
        built.transform.position = transform.position;
        var sr = built.AddComponent<SpriteRenderer>();
        sr.sprite = order.buildingData.icon;
        sr.sortingOrder = 0;
        built.AddComponent<BuildingInstance>().Initialize(order.buildingData, order.tileOrigin);


// free placeholder
        Destroy(gameObject);


// remove from queue front if it is the same order
        var peek = ConstructionQueue.Instance.Peek();
        if (peek == order)
        {
            ConstructionQueue.Instance.Dequeue();
        }
    }
}