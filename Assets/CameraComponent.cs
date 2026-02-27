using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraComponent : MonoBehaviour
{
    public static float focalLenth = 300f;

    public Vector2 vanishingPoint = Vector2.zero;
    public static Vector2 VanishingPoint;

    private void Awake()
    {
        VanishingPoint = vanishingPoint;
    }
}
