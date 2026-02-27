using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public Vector3 itemPosition;
    private SpriteRenderer spriteRenderer;
    public float targetLaneX;
    public float startZ;
    public float groundY = -3.5f;

    public int laneIndex;
    private Player player;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if(spriteRenderer != null)
        {
            spriteRenderer.color = GetRandomColor();
        }
        player = FindFirstObjectByType<Player>();
    }

    private void Update()
    {
        var perspective = CameraComponent.focalLenth /
                          (CameraComponent.focalLenth + itemPosition.z);

        transform.localScale = Vector3.one * perspective;

        float depthPercent = 1f - (itemPosition.z / startZ);
        depthPercent = Mathf.Clamp01(depthPercent);

        float spreadX = Mathf.Lerp(0, targetLaneX, depthPercent);

        float yPos = Mathf.Lerp(
            CameraComponent.VanishingPoint.y,
            groundY,
            depthPercent
        );

        transform.position = new Vector2(spreadX, yPos) * perspective;

        if (itemPosition.z <= 0.1f)
        {
            Destroy(gameObject);
        }

        if (itemPosition.z <= 1f)
        {
            if (player != null && laneIndex == player.currentLane && player.IsGrounded())
            {
                UIManager.Instance.TakeDamage(5f);
            }

            Destroy(gameObject);
        }
    }

    private Color GetRandomColor()
    {
        var rRand = Random.Range(0f, 1f);
        var gRand = Random.Range(0f, 1f);
        var bRand = Random.Range(0f, 1f);
        return new Color(rRand, gRand, bRand);                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                
    }


}
