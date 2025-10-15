// ======= ConstructionQueue.cs (Singleton manager) =======
using System.Collections.Generic;
using UnityEngine;


public class ConstructionQueue : MonoBehaviour
{
    public static ConstructionQueue Instance { get; private set; }
    private Queue<ConstructionOrder> queue = new Queue<ConstructionOrder>();


    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this.gameObject);
        Instance = this;
    }


    public void Enqueue(ConstructionOrder order)
    {
        queue.Enqueue(order);
    }


    public ConstructionOrder Peek() => queue.Count > 0 ? queue.Peek() : null;
    public ConstructionOrder Dequeue() => queue.Count > 0 ? queue.Dequeue() : null;
    public int Count() => queue.Count;
}