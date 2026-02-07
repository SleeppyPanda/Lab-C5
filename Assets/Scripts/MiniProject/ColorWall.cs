using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorWall : MonoBehaviour
{
    public int requiredColorIndex;
    private Collider wallCollider;

    void Start()
    {
        wallCollider = GetComponent<Collider>();
    }

    void Update()
    {
        ColorSystem playerColor = FindObjectOfType<ColorSystem>();

        if (playerColor != null)
        {
            wallCollider.isTrigger = (playerColor.currentColorIndex == requiredColorIndex);
        }
    }
}
