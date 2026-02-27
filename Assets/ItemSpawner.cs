using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;


public class ItemSpawner : MonoBehaviour
{
    public Item itemToSpawn;
    public float speed = 0.01f;
    public List<Item> items = new List<Item>();
    public Transform parent;
    public float maxHorizontal;
    public float minHorizontal;
    public float maxVertical;
    public float minVertical;

    [Header("Lane Settings")]
    public float laneOffset = 2.5f;

    [Header("Depth Settings")]
    public float spawnZ = 100f;

    private void Start()
    {
        InvokeRepeating(nameof(BeginSpawn), 1, 0.3f);
    }

    private void BeginSpawn()
    {
        var spawnedItem = Instantiate(itemToSpawn, parent);

        var pos = GetRandomLocation();

        pos.x = 0;         
        pos.z = spawnZ; 

        spawnedItem.itemPosition = pos;
        spawnedItem.startZ = spawnZ;

        // 🔥 LANE ASSIGNMENT GOES HERE
        int lane = Random.Range(-1, 2);

        spawnedItem.targetLaneX = lane * laneOffset;
        spawnedItem.laneIndex = lane;

        items.Add(spawnedItem);
    }

    private Vector3 GetRandomLocation()
    {
        int lane = Random.Range(-1, 2);
        float xLane = lane * laneOffset;

        float y = CameraComponent.focalLenth == 0
            ? 0
            : CameraComponent.focalLenth;

        return new Vector3(xLane, 0, spawnZ);
    }

    private void Update()
    {
        foreach (var item in items)
        {
            ItemMover(item);
        }


        transform.position = GetRandomLocation();
        List<Transform> children = new List<Transform>();
        foreach(Transform child in transform)
        {
            children.Add(child);
        }       
        children.OrderBy(x => x.position.z);
        
        for(int i = 0 ; i < children.Count; i++)
        {
            children[i].SetSiblingIndex(i);
        }
    }

    private void ItemMover(Item item)
    {
        item.itemPosition.z -= speed;
    }


}
